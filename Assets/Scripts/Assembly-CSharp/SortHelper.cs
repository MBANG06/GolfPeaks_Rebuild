public static class SortHelper
{
	public const int SORTING_MOD = 1000;

	public static int GetSorting(float y)
	{
		return -(int)(y * 1000f);
	}
}
