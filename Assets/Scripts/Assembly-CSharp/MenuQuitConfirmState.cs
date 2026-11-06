using LSTools;

public class MenuQuitConfirmState : AGameState
{
	public readonly AEvent OnYesRequested;

	public readonly AEvent OnNoRequested;

	private UIYesNoPanel m_Panel;

	private bool m_OneFrameInputWaitFinished;

	public MenuQuitConfirmState()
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

	private void HandleYesRequested()
	{
	}

	private void HandleNoRequested()
	{
	}
}
