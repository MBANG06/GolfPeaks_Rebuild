using System;namespace LSTools
{
	public static class LSStringExt
	{
		public static string ReplaceFirst(this string text, string search, string replace)
		{
			int num = text.IndexOf(search);
			if (num < 0)
			{
				return text;
			}
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + search.Length);
			return text2 + replace + text3;
		}

		public static string ReplaceLast(this string text, string search, string replace)
		{
			int num = text.LastIndexOf(search);
			if (num < 0)
			{
				return text;
			}
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(num + search.Length);
			return text2 + replace + text3;
		}
	}
}
