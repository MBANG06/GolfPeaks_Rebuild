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
			OnStateEntered = new AEvent();
			OnStateLeft = new AEvent();
			ParentFSM = new FiniteStateMachine();
			FSM = new FiniteStateMachine();
			Id = id;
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
			HandleUpdate();
			if (FSM.CurrentStateId != -1)
			{
				FSM.Update();
			}
		}

		protected virtual void HandleUpdate()
		{
		}

		public void Leave(AState nextState)
		{
			HandleLeave(nextState);
			if (FSM.CurrentStateId != -1)
			{
				FSM.TransitionTo(-1);
			}
			OnStateLeft.Invoke();
		}

		protected abstract void HandleLeave(AState nextState);

		public override string ToString()
		{
			return GetType().Name;
		}
	}
}
