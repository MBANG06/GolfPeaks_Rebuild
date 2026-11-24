public static class LSMath
{
	public static int Map(int val, int in_min, int in_max, int out_min, int out_max)
	{
		return out_min + (out_max - out_min) * (val - in_min) / (in_max - in_min);
	}

	public static float Map(float val, float in_min, float in_max, float out_min, float out_max)
	{
		return out_min + (val - in_min) * (out_max - out_min) / (in_max - in_min);
	}

	public static double Map(double val, double in_min, double in_max, double out_min, double out_max)
	{
		return out_min + (val - in_min) * (out_max - out_min) / (in_max - in_min);
	}
}
