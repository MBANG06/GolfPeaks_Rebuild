using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GolfEditor
{
	[ExecuteInEditMode]
	public class GolfEditor : MonoBehaviour
	{
		public Vector2 gridSize = new Vector2(5f, 5f);

		public int maxHeight = 3;

		public int maxDepth = -3;

		public ABlock startingType;

		[Multiline(8)]
		public string levelString;

		public string cardString;

		public GameObject tilePrefab;

		public List<TileElement> elements = new List<TileElement>();

		public BlockList blockList;

		public List<Card> cards = new List<Card>();

		[Header("LevelData Asset I/O")]
		public LevelData targetLevelData;

		[HideInInspector]
		public List<TileRoot> roots = new List<TileRoot>();

		public int height
		{
			get
			{
				int num = maxDepth - maxHeight;
				if (maxDepth < maxHeight)
				{
					return -num;
				}
				return num;
			}
		}

		public string CardsToString
		{
			get
			{
				if (cards == null || cards.Count == 0)
				{
					return string.Empty;
				}
				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < cards.Count; i++)
				{
					if (cards[i] == null)
					{
						continue;
					}
					if (sb.Length > 0)
					{
						sb.Append(';');
					}
					sb.Append(cards[i].ToString());
				}
				return sb.ToString();
			}
		}

		public void DestroyGrid()
		{
			if (elements != null)
			{
				for (int i = elements.Count - 1; i >= 0; i--)
				{
					TileElement el = elements[i];
					if (el != null)
					{
						DestroyObject(el.gameObject);
					}
				}
				elements.Clear();
			}
			for (int i = transform.childCount - 1; i >= 0; i--)
			{
				Transform child = transform.GetChild(i);
				if (child != null)
				{
					DestroyObject(child.gameObject);
				}
			}
			if (roots != null)
			{
				roots.Clear();
			}
		}

		public void RebuildGrid(ABlock block)
		{
			if (blockList != null && blockList.Blocks != null)
			{
				int defaultType = blockList.Blocks.IndexOf(block);
				if (defaultType >= 0)
				{
					RebuildGrid(defaultType);
					return;
				}
			}
			RebuildGrid(0);
		}

		public void RebuildGrid(int defaultType = 0)
		{
			int cols = Mathf.Max(1, Mathf.RoundToInt(gridSize.x));
			int rows = Mathf.Max(1, Mathf.RoundToInt(gridSize.y));
			gridSize = new Vector2(cols, rows);
			DestroyGrid();

			if (elements == null)
			{
				elements = new List<TileElement>();
			}
			if (roots == null)
			{
				roots = new List<TileRoot>();
			}

			for (int y = 0; y < rows; y++)
			{
				for (int x = 0; x < cols; x++)
				{
					TileRoot root = CreateTile(x, y, defaultType, 0, Rotation.None, 0);
					roots.Add(root);
				}
			}
			ExportStrings();
		}

		public void ExportStrings()
		{
			int cols = Mathf.Max(1, Mathf.RoundToInt(gridSize.x));
			int rows = Mathf.Max(1, Mathf.RoundToInt(gridSize.y));
			StringBuilder sb = new StringBuilder();
			for (int y = 0; y < rows; y++)
			{
				if (y > 0)
				{
					sb.Append('\n');
				}
				for (int x = 0; x < cols; x++)
				{
					if (x > 0)
					{
						sb.Append(';');
					}
					TileRoot root = GetTileRoot(x, y);
					sb.Append(root != null ? root.ToString() : "0");
				}
			}
			levelString = sb.ToString();
			cardString = CardsToString;
		}

		public void LoadFromLevelData(LevelData data)
		{
			if (data == null)
			{
				return;
			}
			targetLevelData = data;
			cards = ParseCards(data.Cards);

			if (string.IsNullOrWhiteSpace(data.Level))
			{
				RebuildGrid(0);
				return;
			}

			string[] rawRows = data.Level.Replace("\r", string.Empty).Split('\n');
			List<string[]> parsedRows = new List<string[]>();
			int maxCols = 0;
			for (int i = 0; i < rawRows.Length; i++)
			{
				if (string.IsNullOrWhiteSpace(rawRows[i]))
				{
					continue;
				}
				string[] cols = rawRows[i].Split(';');
				parsedRows.Add(cols);
				if (cols.Length > maxCols)
				{
					maxCols = cols.Length;
				}
			}
			if (parsedRows.Count == 0 || maxCols == 0)
			{
				RebuildGrid(0);
				return;
			}

			gridSize = new Vector2(maxCols, parsedRows.Count);
			DestroyGrid();
			if (elements == null) elements = new List<TileElement>();
			if (roots == null) roots = new List<TileRoot>();

			for (int y = 0; y < parsedRows.Count; y++)
			{
				string[] cols = parsedRows[y];
				for (int x = 0; x < maxCols; x++)
				{
					int typeId = 0;
					int elevation = 0;
					Rotation rot = Rotation.None;
					int additional = 0;
					if (x < cols.Length && !string.IsNullOrWhiteSpace(cols[x]))
					{
						string[] parts = cols[x].Split(',');
						if (parts.Length > 0) int.TryParse(parts[0].Trim(), out typeId);
						if (parts.Length > 1) int.TryParse(parts[1].Trim(), out elevation);
						if (parts.Length > 2) Enum.TryParse(parts[2].Trim(), true, out rot);
						if (parts.Length > 3) int.TryParse(parts[3].Trim(), out additional);
					}
					TileRoot root = CreateTile(x, y, typeId, elevation, rot, additional);
					roots.Add(root);
				}
			}
			ExportStrings();
		}

		public void SaveToLevelData(LevelData data)
		{
			if (data == null)
			{
				return;
			}
			ExportStrings();
			data.Level = levelString;
			data.Cards = cardString;
		}

		public TileRoot GetTileRoot(int x, int y)
		{
			if (roots == null)
			{
				return null;
			}
			for (int i = 0; i < roots.Count; i++)
			{
				TileRoot root = roots[i];
				if (root != null && Mathf.RoundToInt(root.location.x) == x && Mathf.RoundToInt(root.location.y) == y)
				{
					return root;
				}
			}
			return null;
		}

		public static Color GetDefaultColorForType(int typeId)
		{
			switch (typeId)
			{
			case 0: return new Color(0.95f, 0.85f, 0.25f, 1f); // Start
			case 1: return new Color(0.95f, 0.30f, 0.30f, 1f); // End
			case 2: return new Color(0.35f, 0.78f, 0.40f, 1f); // Grass
			case 3: return new Color(0.20f, 0.55f, 0.90f, 1f); // Water
			case 4: return new Color(0.92f, 0.82f, 0.55f, 1f); // Sand
			case 5: return new Color(0.18f, 0.18f, 0.22f, 1f); // Void
			case 6: return new Color(0.55f, 0.75f, 0.45f, 1f); // Diagonal
			case 7: return new Color(0.45f, 0.65f, 0.38f, 1f); // Slope
			case 8: return new Color(0.10f, 0.10f, 0.12f, 1f); // Hole
			case 9: return new Color(0.75f, 0.55f, 0.30f, 1f); // Ramp
			case 10: return new Color(0.85f, 0.45f, 0.20f, 1f); // Spring
			case 11: return new Color(0.55f, 0.35f, 0.65f, 1f); // SnakeHole
			case 12: return new Color(0.75f, 0.62f, 0.38f, 1f); // QuickSand
			case 13: return new Color(0.70f, 0.35f, 0.90f, 1f); // Portal
			case 14: return new Color(0.70f, 0.92f, 0.98f, 1f); // Ice
			case 15: return new Color(0.50f, 0.65f, 0.85f, 1f); // Conveyor
			case 16: return new Color(0.58f, 0.82f, 0.92f, 1f); // BrokenIce
			case 17: return new Color(0.60f, 0.88f, 0.96f, 1f); // DiagonalIce
			default: return Color.white;
			}
		}

		private TileRoot CreateTile(int x, int y, int typeId, int elevation, Rotation rot, int additional)
		{
			GameObject go = (tilePrefab != null) ? Instantiate(tilePrefab, transform) : GameObject.CreatePrimitive(PrimitiveType.Cube);
			go.name = $"Tile_{x}_{y}";
			go.transform.SetParent(transform, false);
			go.transform.localScale = new Vector3(0.92f, 0.5f, 0.92f);

			TileElement el = go.GetComponent<TileElement>();
			if (el == null)
			{
				el = go.AddComponent<TileElement>();
			}
			if (el.renderer == null)
			{
				el.renderer = go.GetComponentInChildren<MeshRenderer>();
			}

			TileRoot root = new TileRoot
			{
				location = new Vector2(x, y),
				maxDepth = maxDepth,
				maxHeight = maxHeight,
				additional = additional,
				elements = new TileElement[] { el }
			};
			el.root = root;
			elements.Add(el);

			root.SetHeight(elevation);
			root.SetType(typeId, GetDefaultColorForType(typeId), rot);
			return root;
		}

		private static List<Card> ParseCards(string cardData)
		{
			List<Card> result = new List<Card>();
			if (string.IsNullOrWhiteSpace(cardData))
			{
				return result;
			}
			string[] parts = cardData.Split(';');
			for (int i = 0; i < parts.Length; i++)
			{
				if (!string.IsNullOrWhiteSpace(parts[i]))
				{
					result.Add(new Card(parts[i]));
				}
			}
			return result;
		}

		private static void DestroyObject(GameObject obj)
		{
			if (obj == null)
			{
				return;
			}
			if (Application.isPlaying)
			{
				Destroy(obj);
			}
			else
			{
				DestroyImmediate(obj);
			}
		}

		public void OnDrawGizmosSelected()
		{
			Gizmos.matrix = transform.localToWorldMatrix;
			if (roots != null && roots.Count > 0)
			{
				for (int i = 0; i < roots.Count; i++)
				{
					TileRoot root = roots[i];
					if (root == null) continue;
					Gizmos.color = GetDefaultColorForType(root.typeId);
					Vector3 center = new Vector3(root.location.x, root.currentHeight * 0.5f, -root.location.y);
					Gizmos.DrawWireCube(center, new Vector3(0.95f, 0.52f, 0.95f));
				}
				return;
			}
			int cols = Mathf.Max(1, Mathf.RoundToInt(gridSize.x));
			int rows = Mathf.Max(1, Mathf.RoundToInt(gridSize.y));
			Gizmos.color = Color.cyan;
			for (int y = 0; y < rows; y++)
			{
				for (int x = 0; x < cols; x++)
				{
					Gizmos.DrawWireCube(new Vector3(x, 0f, -y), new Vector3(0.95f, 0.5f, 0.95f));
				}
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
