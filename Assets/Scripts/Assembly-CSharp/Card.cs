using System.Collections.Generic;
using System;
public class Card
{
	public class CardSorter : IComparer<Card>
	{
		public int Compare(Card x, Card y)
		{
			if (x.Air >= 1 && x.Roll >= 1)
			{
				if (y.Air < 1 || y.Roll < 1)
				{
					return 1;
				}
			}
			else if (y.Air >= 1 && y.Roll >= 1)
			{
				return -1;
			}
			return CompareDefault(x, y);
		}

		public static int CompareDefault(Card x, Card y, bool useID = true)
		{
			if (x.Air != y.Air)
			{
				return x.Air.CompareTo(y.Air);
			}
			if (x.Roll != y.Roll)
			{
				return x.Roll.CompareTo(y.Roll);
			}
			if (useID)
			{
				return x.Id.CompareTo(y.Id);
			}
			return 0;
		}
	}

	public int Id { get; private set; }

	public int Air { get; private set; }

	public int Roll { get; private set; }

	public Card(int id, int air, int roll)
	{
		Id = id;
		Air = air;
		Roll = roll;
	}

	public override string ToString()
	{
		return string.Format("{0},{1}", Air, Roll);
	}
}