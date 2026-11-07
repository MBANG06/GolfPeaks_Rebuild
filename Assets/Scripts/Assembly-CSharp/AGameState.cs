using LSTools;

public abstract class AGameState : AState
{
	protected AEventBinder m_Binder;

	public AGameState(EGameStateID id)
		: base(0)
	{
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Binder.Unbind();
	}
}
