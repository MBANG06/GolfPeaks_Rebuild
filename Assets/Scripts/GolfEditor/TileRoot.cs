using System;
using UnityEngine;

namespace GolfEditor
{
	[Serializable]
	public class TileRoot
	{
		private static readonly int ColorPropId = Shader.PropertyToID("_Color");
		private static readonly int BaseColorPropId = Shader.PropertyToID("_BaseColor");

		public TileElement[] elements;

		public int typeId;

		public Vector2 location;

		public Rotation rotation;

		public int additional;

		public int maxDepth = -3;

		public int maxHeight = 3;

		public int tmpHeight;

		public int currentHeight => tmpHeight;

		public void SetHeight(int val)
		{
			int min = Mathf.Min(maxDepth, maxHeight);
			int max = Mathf.Max(maxDepth, maxHeight);
			tmpHeight = Mathf.Clamp(val, min, max);
			if (elements == null)
			{
				return;
			}
			if (elements.Length == 1)
			{
				TileElement el = elements[0];
				if (el != null)
				{
					el.level = tmpHeight;
					el.transform.localPosition = new Vector3(location.x, tmpHeight * 0.5f, -location.y);
				}
				return;
			}
			for (int i = 0; i < elements.Length; i++)
			{
				TileElement el = elements[i];
				if (el != null)
				{
					el.gameObject.SetActive(el.level <= tmpHeight);
				}
			}
		}

		public void SetType(int i, Color col, Rotation newRotation = Rotation.None, Sprite sprite = null)
		{
			typeId = i;
			rotation = newRotation;
			if (elements == null)
			{
				return;
			}
			MaterialPropertyBlock mpb = new MaterialPropertyBlock();
			mpb.SetColor(ColorPropId, col);
			mpb.SetColor(BaseColorPropId, col);
			for (int idx = 0; idx < elements.Length; idx++)
			{
				TileElement el = elements[idx];
				if (el == null)
				{
					continue;
				}
				if (el.renderer != null && col.a > 0f)
				{
					el.renderer.SetPropertyBlock(mpb);
				}
				if (el.directionObj != null)
				{
					el.directionObj.SetActive(newRotation != Rotation.None);
					el.directionObj.transform.localEulerAngles = new Vector3(0f, GetRotationAngle(newRotation), 0f);
				}
			}
		}

		private static float GetRotationAngle(Rotation rot)
		{
			switch (rot)
			{
			case Rotation.NW:
				return 0f;
			case Rotation.NE:
				return 90f;
			case Rotation.SE:
				return 180f;
			case Rotation.SW:
				return 270f;
			default:
				return 0f;
			}
		}

		public override string ToString()
		{
			if (additional != 0)
			{
				return string.Concat(typeId, ",", tmpHeight, ",", rotation, ",", additional);
			}
			if (rotation != Rotation.None)
			{
				return string.Concat(typeId, ",", tmpHeight, ",", rotation);
			}
			if (tmpHeight != 0)
			{
				return string.Concat(typeId, ",", tmpHeight);
			}
			return typeId.ToString();
		}
	}
}
