using System;namespace LSTools
{
	public abstract class AState
	{
		public AEvent OnStateEntered;

		public AEvent OnStateLeft;

		public FiniteStateMachine ParentFSM;

		public FiniteStateMachine FSM;

		public const int INVALID_STATE = -1;

		public int Id { get; private set; }

		public AState(int id)
		{
		}

		public void SetParent(FiniteStateMachine parent)
		{
			ParentFSM = parent;
		}

		public void Enter(AState prevState)
		{
			HandleEnter(prevState);
			OnStateEntered.Invoke();
		}

		protected abstract void HandleEnter(AState prevState);

		public void Update()
		{
			//IL_0029: Expected Obj, but got I4
			HandleUpdate();
			FiniteStateMachine fSM = FSM;
			object obj = fSM.CurrentStateId + 1;
			if (obj != null)
			{
				fSM.Update();
			}
		}

		protected virtual void HandleUpdate()
		{
		}

		public void Leave(AState nextState)
		{
			//IL_002d: Expected Obj, but got I4
			//IL_005d: Expected I4, but got I8
			HandleLeave(nextState);
			FiniteStateMachine fSM = FSM;
			object obj = fSM.CurrentStateId + 1;
			if (obj != null)
			{
				fSM.TransitionTo(-1);
			}
			OnStateLeft.Invoke();
		}

		protected abstract void HandleLeave(AState nextState);

		public override string ToString()
		{
			return null;
		}
	}
}
