public static class SortHelper
{
	public const int SORTING_MOD = 1000;

	public static int GetSorting(float y)
	{
		//IL_0019: Invalid comparison between F4 and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		//IL_003d: Expected F4, but got I8
		float num = y * 1.1488461E+09f;
		float num2 = ((num != 2.139095E+09f) ? num : 2.1474836E+09f);
		return (int)(0 - num2);
	}
}
