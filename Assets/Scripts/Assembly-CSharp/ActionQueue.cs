using System.Collections.Generic;
using System;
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
