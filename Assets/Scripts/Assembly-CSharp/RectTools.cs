using System;
using UnityEngine;

public static class RectTools
{
	public static Rect[] SplitHorizontal(this Rect rect)
	{
		return rect.SplitHorizontal(new float[1] { 0.5f });
	}

	public static Rect[] SplitHorizontal(this Rect rect, float ratio)
	{
		return rect.SplitHorizontal(new float[1] { ratio });
	}

	public static Rect[] SplitHorizontal(this Rect rect, params float[] ratios)
	{
		Rect[] array = new Rect[ratios.Length + 1];
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = (i < ratios.Length) ? ratios[i] : 1f - num;
			float num3 = rect.width * num;
			float width = rect.width * num2;
			num += num2;
			array[i] = new Rect(rect.x + num3, rect.y, width, rect.height);
		}
		return array;
	}

	public static Rect[] SplitVertical(this Rect rect)
	{
		return rect.SplitVertical(new float[1] { 0.5f });
	}

	public static Rect[] SplitVertical(this Rect rect, float ratio)
	{
		return rect.SplitVertical(new float[1] { ratio });
	}

	public static Rect[] SplitVertical(this Rect rect, params float[] ratios)
	{
		Rect[] array = new Rect[ratios.Length + 1];
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = (i < ratios.Length) ? ratios[i] : 1f - num;
			float num3 = rect.height * num;
			float height = rect.height * num2;
			num += num2;
			array[i] = new Rect(rect.x, rect.y + num3, rect.width, height);
		}
		return array;
	}
}
