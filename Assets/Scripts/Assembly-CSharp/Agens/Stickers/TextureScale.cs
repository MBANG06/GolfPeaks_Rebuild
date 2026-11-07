using UnityEngine;
using System;using System.Runtime.CompilerServices;
namespace Agens.Stickers
{
	public static class TextureScale
	{
		public static Texture2D ScaledResized(Texture2D src, int width, int height, Color backgroundColor, float fillPercentage, FilterMode mode = FilterMode.Trilinear, ScaleMode anchor = ScaleMode.ScaleToFit)
		{
			return null;
		}

		private static RenderTexture CreateScaledTexture(Texture2D src, int width, int height, Color backgroundColor, float fillPercentage, FilterMode fmode = FilterMode.Trilinear, ScaleMode scaleMode = ScaleMode.ScaleToFit)
		{
			return null;
		}

		private static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, float imageAspect = 0f)
		{
		}

		private static bool CalculateScaledTextureRects(Rect position, ScaleMode scaleMode, float imageAspect, ref Rect outScreenRect, ref Rect outSourceRect)
		{
			return false;
		}
	}
}
