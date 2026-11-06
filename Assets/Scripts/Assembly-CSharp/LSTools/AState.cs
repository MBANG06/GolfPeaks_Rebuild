namespace LSTools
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
		}

		public void Enter(AState prevState)
		{
		}

		protected abstract void HandleEnter(AState prevState);

		public void Update()
		{
		}

		protected virtual void HandleUpdate()
		{
		}

		public void Leave(AState nextState)
		{
		}

		protected abstract void HandleLeave(AState nextState);

		public override string ToString()
		{
			return null;
		}
	}
}
