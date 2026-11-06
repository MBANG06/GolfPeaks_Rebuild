using LSTools;
using Rewired;

public class PlaySelectState : AGameState
{
	public readonly AEvent<Card, EDirection> OnFinished;

	public readonly AEvent OnUndoRequested;

	private Card m_CurrentCard;

	private EDirection m_CurrentDirection;

	private LevelManager m_LevelMgr;

	private UIHandPanel m_HandPanel;

	private UIGameTouchPanel m_TouchPanel;

	private OptionsManager m_Options;

	public PlaySelectState()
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

	private void UpdateDirectionInput(Player player, ControllerType type)
	{
	}

	private void UpdateCardInput(Player player)
	{
	}

	private void ChangeCardSelection(int offset)
	{
	}

	private void UpdateUndoInput(Player player)
	{
	}

	private void UpdateExecuteInput(Player player)
	{
	}

	private void CheckCardAutoSelect()
	{
	}

	private bool CheckIfHandCardsAreIdentical()
	{
		return false;
	}

	private void HandleCardClicked(int i, bool skipSFX)
	{
	}

	private void HandleCardClicked(Card card)
	{
	}

	public void HandleCardClicked(Card card, bool skipSFX)
	{
	}

	private void HandleDirectionSelected(EDirection dir, bool canLaunch = true)
	{
	}

	private void HandleUndoClicked()
	{
	}

	private void HandleAimStarted()
	{
	}

	private void HandleLaunchRequested()
	{
	}
}
