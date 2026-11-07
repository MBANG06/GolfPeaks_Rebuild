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
			if (FSM != null)
			{
				FSM.Update();
			}
		}

		protected override void HandleUninitialization()
		{
			//IL_0033: Expected I4, but got I8
			if (FSM != null)
			{
				FSM.TransitionTo(-1);
			}
		}

		protected void AddState(AState state)
		{
			FSM.AddState(state);
		}
	}
}
