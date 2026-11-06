using System.Collections.Generic;

public class ActionQueue
{
	public int CurrentIndex;

	public List<AAction> Actions { get; private set; }

	public bool Update()
	{
		return false;
	}

	public void AddAction(AAction action)
	{
	}
}
