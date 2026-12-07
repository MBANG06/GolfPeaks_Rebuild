using UnityEditor;
using UnityEngine;

namespace GolfEditor
{
	[CustomEditor(typeof(GolfEditor))]
	public class GolfEditorInspector : Editor
	{
		private int m_SelectedX;
		private int m_SelectedY;

		public override void OnInspectorGUI()
		{
			GolfEditor editor = (GolfEditor)target;

			DrawDefaultInspector();

			EditorGUILayout.Space(8f);
			EditorGUILayout.LabelField("Grid & LevelData Actions", EditorStyles.boldLabel);

			EditorGUILayout.BeginHorizontal();
			if (GUILayout.Button("Rebuild Empty Grid"))
			{
				Undo.RecordObject(editor, "Rebuild GolfEditor Grid");
				if (editor.startingType != null)
				{
					editor.RebuildGrid(editor.startingType);
				}
				else
				{
					editor.RebuildGrid(0);
				}
				EditorUtility.SetDirty(editor);
			}
			if (GUILayout.Button("Destroy Grid"))
			{
				Undo.RecordObject(editor, "Destroy GolfEditor Grid");
				editor.DestroyGrid();
				EditorUtility.SetDirty(editor);
			}
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			GUI.enabled = editor.targetLevelData != null;
			if (GUILayout.Button("Load From LevelData"))
			{
				Undo.RecordObject(editor, "Load LevelData into GolfEditor");
				editor.LoadFromLevelData(editor.targetLevelData);
				m_SelectedX = 0;
				m_SelectedY = 0;
				EditorUtility.SetDirty(editor);
			}
			if (GUILayout.Button("Save To LevelData"))
			{
				Undo.RecordObject(editor.targetLevelData, "Save GolfEditor to LevelData");
				editor.SaveToLevelData(editor.targetLevelData);
				EditorUtility.SetDirty(editor.targetLevelData);
				AssetDatabase.SaveAssets();
			}
			GUI.enabled = true;
			EditorGUILayout.EndHorizontal();

			if (GUILayout.Button("Export Strings"))
			{
				Undo.RecordObject(editor, "Export GolfEditor Strings");
				editor.ExportStrings();
				EditorUtility.SetDirty(editor);
			}

			DrawTileInspector(editor);
		}

		private void DrawTileInspector(GolfEditor editor)
		{
			if (editor.roots == null || editor.roots.Count == 0)
			{
				return;
			}

			EditorGUILayout.Space(8f);
			EditorGUILayout.LabelField("Tile Inspector", EditorStyles.boldLabel);

			int maxX = Mathf.Max(0, Mathf.RoundToInt(editor.gridSize.x) - 1);
			int maxY = Mathf.Max(0, Mathf.RoundToInt(editor.gridSize.y) - 1);
			m_SelectedX = EditorGUILayout.IntSlider("Tile X", Mathf.Clamp(m_SelectedX, 0, maxX), 0, maxX);
			m_SelectedY = EditorGUILayout.IntSlider("Tile Y", Mathf.Clamp(m_SelectedY, 0, maxY), 0, maxY);

			TileRoot tile = editor.GetTileRoot(m_SelectedX, m_SelectedY);
			if (tile == null)
			{
				EditorGUILayout.HelpBox($"No tile found at ({m_SelectedX}, {m_SelectedY}). Click 'Rebuild Empty Grid' or 'Load From LevelData'.", MessageType.Info);
				return;
			}

			EditorGUI.BeginChangeCheck();
			int newType = tile.typeId;
			if (editor.blockList != null && editor.blockList.Blocks != null && editor.blockList.Blocks.Count > 0)
			{
				string[] blockNames = editor.blockList.GetBlockNames();
				int clampedType = Mathf.Clamp(tile.typeId, 0, blockNames.Length - 1);
				newType = EditorGUILayout.Popup("Block Type", clampedType, blockNames);
			}
			else
			{
				newType = EditorGUILayout.IntField("Block Type ID", tile.typeId);
			}

			int minElev = Mathf.Min(editor.maxDepth, editor.maxHeight);
			int maxElev = Mathf.Max(editor.maxDepth, editor.maxHeight);
			int newHeight = EditorGUILayout.IntSlider("Elevation", tile.tmpHeight, minElev, maxElev);
			Rotation newRot = (Rotation)EditorGUILayout.EnumPopup("Rotation", tile.rotation);
			int newAdditional = EditorGUILayout.IntField("Additional (Portal ID)", tile.additional);

			if (EditorGUI.EndChangeCheck())
			{
				Undo.RecordObject(editor, "Edit GolfEditor Tile");
				tile.maxDepth = editor.maxDepth;
				tile.maxHeight = editor.maxHeight;
				tile.additional = newAdditional;
				tile.SetHeight(newHeight);
				tile.SetType(newType, GolfEditor.GetDefaultColorForType(newType), newRot);
				editor.ExportStrings();
				EditorUtility.SetDirty(editor);
				SceneView.RepaintAll();
			}
		}
	}
}
