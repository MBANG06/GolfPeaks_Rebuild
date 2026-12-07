using System;
using System.Collections.Generic;
using UnityEngine;

namespace GolfEditor
{
	[CreateAssetMenu(fileName = "GolfEditorSettings", menuName = "Golf Editor/Create settings file")]
	public class GolfEditorSettingsScript : ScriptableObject
	{
		public int itemsCount;

		public LevelTypeDefinition[] types;

		public string[] typeNames
		{
			get
			{
				if (types == null)
				{
					return Array.Empty<string>();
				}
				string[] names = new string[types.Length];
				for (int i = 0; i < types.Length; i++)
				{
					names[i] = (types[i] != null && !string.IsNullOrEmpty(types[i].name)) ? types[i].name : ("Type " + i);
				}
				return names;
			}
		}

		public bool IsIDAvailable(int id)
		{
			return types != null && id >= 0 && id < types.Length;
		}

		public int AddItem()
		{
			int oldLen = (types != null) ? types.Length : 0;
			Array.Resize(ref types, oldLen + 1);
			types[oldLen] = new LevelTypeDefinition
			{
				name = "Type " + oldLen,
				color = Color.white
			};
			itemsCount = types.Length;
			return oldLen;
		}

		public void MoveItemUp(int i)
		{
			if (types == null || i <= 0 || i >= types.Length)
			{
				return;
			}
			LevelTypeDefinition temp = types[i];
			types[i] = types[i - 1];
			types[i - 1] = temp;
		}

		public void MoveItemDown(int i)
		{
			if (types == null || i < 0 || i >= types.Length - 1)
			{
				return;
			}
			LevelTypeDefinition temp = types[i];
			types[i] = types[i + 1];
			types[i + 1] = temp;
		}

		public void RemoveItem(int i)
		{
			if (!IsIDAvailable(i))
			{
				return;
			}
			List<LevelTypeDefinition> list = new List<LevelTypeDefinition>(types);
			list.RemoveAt(i);
			types = list.ToArray();
			itemsCount = types.Length;
		}

		public Material GetMaterial(int i)
		{
			if (IsIDAvailable(i) && types[i] != null)
			{
				return types[i].material;
			}
			return null;
		}
	}
}
