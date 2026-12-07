using System;
using System.Collections.Generic;

public class ActionQueue
{
	public int CurrentIndex;

	public List<AAction> Actions { get; private set; }

	public ActionQueue()
	{
		Actions = new List<AAction>();
	}

	public bool Update()
	{
		if (Actions == null)
		{
			throw new NullReferenceException();
		}
		int index = CurrentIndex;
		int count = Actions.Count;
		if (index < count)
		{
			AAction action = Actions[index];
			if (action == null)
			{
				throw new NullReferenceException();
			}
			if (action.Update())
			{
				CurrentIndex = index + 1;
			}
		}
		return count <= index;
	}

	public void AddAction(AAction action)
	{
		Actions.Add(action);
	}
}
