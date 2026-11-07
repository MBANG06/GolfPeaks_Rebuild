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
			string[] array = str.Split(',');
			air = Convert.ToInt32(str[0]);
			roll = Convert.ToInt32(str[1]);
		}

		public override string ToString()
		{
			return null;
		}
	}
}
