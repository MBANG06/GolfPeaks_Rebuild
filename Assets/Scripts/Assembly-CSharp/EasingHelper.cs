using System;using UnityEngine;public class EasingHelper
{
	public enum Ease
	{
		EaseInQuad = 0,
		EaseOutQuad = 1,
		EaseInOutQuad = 2,
		EaseInCubic = 3,
		EaseOutCubic = 4,
		EaseInOutCubic = 5,
		EaseInQuart = 6,
		EaseOutQuart = 7,
		EaseInOutQuart = 8,
		EaseInQuint = 9,
		EaseOutQuint = 10,
		EaseInOutQuint = 11,
		EaseInSine = 12,
		EaseOutSine = 13,
		EaseInOutSine = 14,
		EaseInExpo = 15,
		EaseOutExpo = 16,
		EaseInOutExpo = 17,
		EaseInCirc = 18,
		EaseOutCirc = 19,
		EaseInOutCirc = 20,
		Linear = 21,
		Spring = 22,
		EaseInBounce = 23,
		EaseOutBounce = 24,
		EaseInOutBounce = 25,
		EaseInBack = 26,
		EaseOutBack = 27,
		EaseInOutBack = 28,
		EaseInElastic = 29,
		EaseOutElastic = 30,
		EaseInOutElastic = 31
	}

	public delegate float Function(float s, float e, float v);

	private const float NATURAL_LOG_OF_2 = 0.6931472f;

	public static float Linear(float start, float end, float value)
	{
		return 0f;
	}

	public static float Spring(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInQuad(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		return num3 + start;
	}

	public static float EaseOutQuad(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = value + -2f;
		float num4 = num2 * num3;
		return start - num4;
	}

	public static float EaseInOutQuad(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num5;
		if ((double)num < 1.0)
		{
			float num3 = num2 * 0.5f;
			float num4 = num3 * num;
			num5 = num * num4;
		}
		else
		{
			float num6 = num + -1f;
			float num7 = num2 * -0.5f;
			float num8 = num6 + -2f;
			float num9 = num6 * num8;
			float num10 = num9 + -1f;
			num5 = num7 * num10;
		}
		return num5 + start;
	}

	public static float EaseInCubic(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = num3 * value;
		return num4 + start;
	}

	public static float EaseOutCubic(float start, float end, float value)
	{
		float num = value + -1f;
		float num2 = num * num;
		float num3 = num * num2;
		float num4 = end - start;
		float num5 = num3 + 1f;
		float num6 = num4 * num5;
		return num6 + start;
	}

	public static float EaseInOutCubic(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num6;
		if ((double)num < 1.0)
		{
			float num3 = num2 * 0.5f;
			float num4 = num3 * num;
			float num5 = num * num4;
			num6 = num * num5;
		}
		else
		{
			float num7 = num + -2f;
			float num8 = num7 * num7;
			float num9 = num7 * num8;
			float num10 = num2 * 0.5f;
			float num11 = num9 + 2f;
			num6 = num10 * num11;
		}
		return num6 + start;
	}

	public static float EaseInQuart(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = num3 * value;
		float num5 = num4 * value;
		return num5 + start;
	}

	public static float EaseOutQuart(float start, float end, float value)
	{
		float num = value + -1f;
		float num2 = num * num;
		float num3 = num * num2;
		float num4 = num * num3;
		float num5 = end - start;
		float num6 = num4 + -1f;
		float num7 = num5 * num6;
		return start - num7;
	}

	public static float EaseInOutQuart(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num7;
		if ((double)num < 1.0)
		{
			float num3 = num2 * 0.5f;
			float num4 = num3 * num;
			float num5 = num * num4;
			float num6 = num * num5;
			num7 = num * num6;
		}
		else
		{
			float num8 = num + -2f;
			float num9 = num2 * -0.5f;
			float num10 = num8 * num8;
			float num11 = num8 * num10;
			float num12 = num8 * num11;
			float num13 = num12 + -2f;
			num7 = num9 * num13;
		}
		return num7 + start;
	}

	public static float EaseInQuint(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * value;
		float num3 = num2 * value;
		float num4 = num3 * value;
		float num5 = num4 * value;
		float num6 = num5 * value;
		return num6 + start;
	}

	public static float EaseOutQuint(float start, float end, float value)
	{
		float num = value + -1f;
		float num2 = num * num;
		float num3 = num * num2;
		float num4 = num * num3;
		float num5 = num * num4;
		float num6 = end - start;
		float num7 = num5 + 1f;
		float num8 = num6 * num7;
		return num8 + start;
	}

	public static float EaseInOutQuint(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num8;
		if ((double)num < 1.0)
		{
			float num3 = num2 * 0.5f;
			float num4 = num3 * num;
			float num5 = num * num4;
			float num6 = num * num5;
			float num7 = num * num6;
			num8 = num * num7;
		}
		else
		{
			float num9 = num + -2f;
			float num10 = num9 * num9;
			float num11 = num9 * num10;
			float num12 = num9 * num11;
			float num13 = num9 * num12;
			float num14 = num2 * 0.5f;
			float num15 = num13 + 2f;
			num8 = num14 * num15;
		}
		return num8 + start;
	}

	public static float EaseInSine(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutSine(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutSine(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInExpo(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutExpo(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutExpo(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInCirc(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutCirc(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutCirc(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInBounce(float start, float end, float value)
	{
		float num = end - start;
		float value2 = 1f - value;
		float num2 = EaseOutBounce(0f, num, value2);
		float num3 = num - num2;
		return num3 + start;
	}

	public static float EaseOutBounce(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutBounce(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + value;
		float num5;
		if ((double)value < 0.5)
		{
			float value2 = 1f - num2;
			float num3 = EaseOutBounce(0f, num, value2);
			float num4 = num - num3;
			num5 = num4 * 0.5f;
		}
		else
		{
			float value3 = num2 + -1f;
			float num6 = EaseOutBounce(0f, num, value3);
			float num7 = num6 * 0.5f;
			float num8 = num * 0.5f;
			num5 = num8 + num7;
		}
		return num5 + start;
	}

	public static float EaseInBack(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutBack(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutBack(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInElastic(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutElastic(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutElastic(float start, float end, float value)
	{
		return 0f;
	}

	public static float LinearD(float start, float end, float value)
	{
		return end - start;
	}

	public static float EaseInQuadD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num + num;
		return num2 * value;
	}

	public static float EaseOutQuadD(float start, float end, float value)
	{
		//IL_0018: Expected Obj, but got F4
		float num = end - start;
		object obj = 0f - num;
		float num2 = value + -2f;
		float num3 = (float)obj * value;
		float num4 = num * num2;
		return num3 - num4;
	}

	public static float EaseInOutQuadD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num + -1f;
		double num4 = 1.0 - (double)num3;
		if ((double)num < 1.0)
		{
			num4 = num;
		}
		return num2 * (float)num4;
	}

	public static float EaseInCubicD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * 3f;
		float num3 = num2 * value;
		return num3 * value;
	}

	public static float EaseOutCubicD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + -1f;
		float num3 = num * 3f;
		float num4 = num3 * num2;
		return num2 * num4;
	}

	public static float EaseInOutCubicD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num + -2f;
		if ((double)num < 1.0)
		{
			num3 = num;
		}
		float num4 = num2 * 1.5f;
		float num5 = num4 * num3;
		return num3 * num5;
	}

	public static float EaseInQuartD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * 4f;
		float num3 = num2 * value;
		float num4 = num3 * value;
		return num4 * value;
	}

	public static float EaseOutQuartD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + -1f;
		float num3 = num * -4f;
		float num4 = num3 * num2;
		float num5 = num2 * num4;
		return num2 * num5;
	}

	public static float EaseInOutQuartD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num + -2f;
		double num4 = ((!((double)num < 1.0)) ? (-2.0) : 2.0);
		if (!((double)num < 1.0))
		{
			num = num3;
		}
		float num5 = num2 * (float)num4;
		float num6 = num5 * num;
		float num7 = num * num6;
		return num * num7;
	}

	public static float EaseInQuintD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = num * 5f;
		float num3 = num2 * value;
		float num4 = num3 * value;
		float num5 = num4 * value;
		return num5 * value;
	}

	public static float EaseOutQuintD(float start, float end, float value)
	{
		float num = end - start;
		float num2 = value + -1f;
		float num3 = num * 5f;
		float num4 = num3 * num2;
		float num5 = num2 * num4;
		float num6 = num2 * num5;
		return num2 * num6;
	}

	public static float EaseInOutQuintD(float start, float end, float value)
	{
		float num = value + value;
		float num2 = end - start;
		float num3 = num + -2f;
		if ((double)num < 1.0)
		{
			num3 = num;
		}
		float num4 = num2 * 2.5f;
		float num5 = num4 * num3;
		float num6 = num3 * num5;
		float num7 = num3 * num6;
		return num3 * num7;
	}

	public static float EaseInSineD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutSineD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutSineD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInExpoD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutExpoD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutExpoD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInCircD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutCircD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutCircD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInBounceD(float start, float end, float value)
	{
		float end2 = end - start;
		float value2 = 1f - value;
		return EaseOutBounceD(0f, end2, value2);
	}

	public static float EaseOutBounceD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutBounceD(float start, float end, float value)
	{
		float end2 = end - start;
		float num = value + value;
		float value2;
		if ((double)value < 0.5)
		{
			double num2 = 1.0 - (double)num;
			value2 = (float)num2;
		}
		else
		{
			value2 = num + -1f;
		}
		float num3 = EaseOutBounceD(0f, end2, value2);
		return num3 * 0.5f;
	}

	public static float EaseInBackD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutBackD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutBackD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInElasticD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseOutElasticD(float start, float end, float value)
	{
		return 0f;
	}

	public static float EaseInOutElasticD(float start, float end, float value)
	{
		return 0f;
	}

	public static float SpringD(float start, float end, float value)
	{
		return 0f;
	}

	public static Function GetEasingFunction(Ease easingFunction)
	{
		return null;
	}

	public static Function GetEasingFunctionDerivative(Ease easingFunction)
	{
		return null;
	}
}
