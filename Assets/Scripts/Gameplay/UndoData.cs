using System;
public struct UndoData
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
		return string.Format("[{0},{1}] -> ({2})", PrevPosition.X, PrevPosition.Y, Card);
	}
}