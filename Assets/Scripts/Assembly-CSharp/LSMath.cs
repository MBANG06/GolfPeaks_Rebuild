public static class LSMath
{
	public static int Map(int val, int in_min, int in_max, int out_min, int out_max)
	{
		return 0;
	}

	public static float Map(float val, float in_min, float in_max, float out_min, float out_max)
	{
		float num = val - in_min;
		float num2 = out_max - out_min;
		float num3 = num * num2;
		float num4 = in_max - in_min;
		float num5 = num3 / num4;
		return num5 + out_min;
	}

	public static double Map(double val, double in_min, double in_max, double out_min, double out_max)
	{
		double num = val - in_min;
		double num2 = out_max - out_min;
		double num3 = num * num2;
		double num4 = in_max - in_min;
		double num5 = num3 / num4;
		return num5 + out_min;
	}
}
