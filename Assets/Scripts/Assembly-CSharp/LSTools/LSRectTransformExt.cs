using UnityEngine;

namespace LSTools
{
	public static class LSRectTransformExt
	{
		public static void SetAnchorX(this RectTransform rt, float x)
		{
			rt.anchorMin = new Vector2(x, rt.anchorMin.y);
			rt.anchorMax = new Vector2(x, rt.anchorMax.y);
		}

		public static void SetAnchorY(this RectTransform rt, float y)
		{
			rt.anchorMin = new Vector2(rt.anchorMin.x, y);
			rt.anchorMax = new Vector2(rt.anchorMax.x, y);
		}
	}
}
