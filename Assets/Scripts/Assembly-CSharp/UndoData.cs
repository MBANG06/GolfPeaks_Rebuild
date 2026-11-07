using System;public struct UndoData
{
	public ABlock PrevPosition;

	public Card Card;

	public UndoData(ABlock block, Card card)
	{
		PrevPosition = block;
		Card = card;
	}

	public override string ToString()
	{
		return null;
	}
}
