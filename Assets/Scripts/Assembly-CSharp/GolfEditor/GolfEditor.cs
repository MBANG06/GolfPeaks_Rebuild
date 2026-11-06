using System.Collections.Generic;
using UnityEngine;

namespace GolfEditor
{
	public class GolfEditor : MonoBehaviour
	{
		public Vector2 gridSize;

		public int maxHeight;

		public int maxDepth;

		public ABlock startingType;

		public string levelString;

		public string cardString;

		public GameObject tilePrefab;

		public List<TileElement> elements;

		public BlockList blockList;

		public List<Card> cards;

		public int height => 0;

		public string CardsToString => null;

		[ExecuteInEditMode]
		public void DestroyGrid()
		{
		}

		public void RebuildGrid(ABlock block)
		{
		}

		public void RebuildGrid(int defaultType = 0)
		{
		}

		public void OnDrawGizmosSelected()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
