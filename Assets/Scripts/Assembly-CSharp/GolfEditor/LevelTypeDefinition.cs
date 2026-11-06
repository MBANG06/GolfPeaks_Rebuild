using System;
using UnityEngine;

namespace GolfEditor
{
	[Serializable]
	public class LevelTypeDefinition
	{
		public string name;

		public bool canBeRotated;

		public Color color;

		public Sprite sprite;

		public Material material;
	}
}
