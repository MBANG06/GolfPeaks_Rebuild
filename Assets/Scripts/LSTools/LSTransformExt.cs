using UnityEngine;

namespace LSTools
{
	public static class LSTransformExt
	{
		public static void SetLocalPosX(this Transform t, float x)
		{
			t.localPosition = new Vector3(x, t.localPosition.y, t.localPosition.z);
		}

		public static void SetLocalPosY(this Transform t, float y)
		{
			t.localPosition = new Vector3(t.localPosition.x, y, t.localPosition.z);
		}

		public static void SetLocalPosZ(this Transform t, float z)
		{
			t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, z);
		}

		public static void SetLocalEulerX(this Transform t, float x)
		{
			t.localEulerAngles = new Vector3(x, t.localEulerAngles.y, t.localEulerAngles.z);
		}

		public static void SetLocalEulerY(this Transform t, float y)
		{
			t.localEulerAngles = new Vector3(t.localEulerAngles.x, y, t.localEulerAngles.z);
		}

		public static void SetLocalEulerZ(this Transform t, float z)
		{
			t.localEulerAngles = new Vector3(t.localEulerAngles.x, t.localEulerAngles.y, z);
		}

		public static void SetLocalScaleX(this Transform t, float x)
		{
			t.localScale = new Vector3(x, t.localScale.y, t.localScale.z);
		}

		public static void SetLocalScaleY(this Transform t, float y)
		{
			t.localScale = new Vector3(t.localScale.x, y, t.localScale.z);
		}

		public static void SetLocalScaleZ(this Transform t, float z)
		{
			t.localScale = new Vector3(t.localScale.x, t.localScale.y, z);
		}
	}
}
