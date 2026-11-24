using LSTools;

public abstract class AGameState : AState
{
	protected AEventBinder m_Binder = new AEventBinder();

	public AGameState(EGameStateID id)
		: base((int)id)
	{
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Binder.Unbind();
	}
}
