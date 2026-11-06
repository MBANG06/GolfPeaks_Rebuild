using LSTools;

public class MenuOtherGamesState : AGameState
{
	public readonly AEvent OnCloseRequested;

	private UIOtherGamesPanel m_Panel;

	public MenuOtherGamesState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleUpdate()
	{
	}

	protected override void HandleLeave(AState nextState)
	{
	}

	private void UpdateInput()
	{
	}

	private void HandleCloseRequested()
	{
	}
}
