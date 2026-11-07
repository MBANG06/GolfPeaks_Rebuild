using System.Collections.Generic;
using System;
public class Card
{
	public class CardSorter : IComparer<Card>
	{
		public int Compare(Card x, Card y)
		{
			return 0;
		}

		public static int CompareDefault(Card x, Card y, bool useID = true)
		{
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
		return null;
	}
}
