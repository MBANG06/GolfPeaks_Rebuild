using UnityEngine.UI;
using UnityEngine;
namespace LSTools
{
	public static class LSImageExt
	{
		public static void SetColorR(this Image i, float r)
		{
			i.color = new Color(r, i.color.g, i.color.b, i.color.a);
		}

		public static void SetColorG(this Image i, float g)
		{
			i.color = new Color(i.color.r, g, i.color.b, i.color.a);
		}

		public static void SetColorB(this Image i, float b)
		{
			i.color = new Color(i.color.r, i.color.g, b, i.color.a);
		}

		public static void SetColorA(this Image i, float a)
		{
			i.color = new Color(i.color.r, i.color.g, i.color.b, a);
		}
	}
}
