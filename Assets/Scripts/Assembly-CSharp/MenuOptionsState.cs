using LSTools;
using Rewired;

public class MenuOptionsState : AGameState
{
	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnOtherGamesRequested;

	public readonly AEvent OnQuitRequested;

	private UIMenuOptionsPanel m_Panel;

	private MenuClearSaveState m_ClearSaveState;

	private bool m_ShouldHidePanel;

	public MenuOptionsState()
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

	private void UpdateScroll()
	{
	}

	private void UpdateLevelSelectInput(Player player)
	{
	}

	private void UpdateQuitInput()
	{
	}

	private void HandleLevelSelectInputRequested()
	{
	}

	public void SetShouldHidePanel(bool set)
	{
	}

	protected void HandleClearSavePopupRequested()
	{
	}

	protected void HandleClearSaveYesRequested()
	{
	}

	protected void HandleClearSaveNoRequested()
	{
	}
}
