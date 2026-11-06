public struct UndoData
{
	public ABlock PrevPosition;

	public Card Card;

	public UndoData(ABlock block, Card card)
	{
		PrevPosition = null;
		Card = null;
	}

	public override string ToString()
	{
		return null;
	}
}
