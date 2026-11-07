using UnityEngine;
using System;using System.Collections.Generic;using System.Runtime.CompilerServices;
namespace GolfEditor
{
	[CreateAssetMenu(fileName = "GolfEditorSettings", menuName = "Golf Editor/Create settings file")]
	public class GolfEditorSettingsScript : ScriptableObject
	{
		public int itemsCount;

		public LevelTypeDefinition[] types;

		public string[] typeNames => null;

		public bool IsIDAvailable(int id)
		{
			return true;
		}

		public int AddItem()
		{
			return 0;
		}

		public void MoveItemUp(int i)
		{
		}

		public void MoveItemDown(int i)
		{
		}

		public void RemoveItem(int i)
		{
		}

		public Material GetMaterial(int i)
		{
			return null;
		}
	}
}
