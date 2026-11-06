namespace LSTools
{
	public abstract class AFSMModule : AModule
	{
		public FiniteStateMachine FSM { get; protected set; }

		protected override void HandleInitialization()
		{
		}

		protected virtual void Update()
		{
		}

		protected override void HandleUninitialization()
		{
		}

		protected void AddState(AState state)
		{
		}
	}
}
