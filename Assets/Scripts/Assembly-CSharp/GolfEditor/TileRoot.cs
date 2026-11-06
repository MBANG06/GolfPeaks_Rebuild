using System;
using UnityEngine;

namespace GolfEditor
{
	[Serializable]
	public class TileRoot
	{
		public TileElement[] elements;

		public int typeId;

		public Vector2 location;

		public Rotation rotation;

		public int maxDepth;

		public int maxHeight;

		public int tmpHeight;

		public int currentHeight => 0;

		public void SetHeight(int val)
		{
		}

		public void SetType(int i, Color col, Rotation newRotation = Rotation.None, Sprite sprite = null)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
