using System;

namespace GolfEditor
{
	[Serializable]
	public class Card
	{
		public int air;

		public int roll;

		public Card(int a, int r)
		{
			air = a;
			roll = r;
		}

		public Card(string str)
		{
			if (string.IsNullOrWhiteSpace(str))
			{
				return;
			}
			string[] array = str.Split(',');
			if (array.Length > 0)
			{
				int.TryParse(array[0].Trim(), out air);
			}
			if (array.Length > 1)
			{
				int.TryParse(array[1].Trim(), out roll);
			}
		}

		public override string ToString()
		{
			return air + "," + roll;
		}
	}
}
