using LSTools;
using Rewired;

public class PlayExecuteState : AGameState
{
	public readonly AEvent OnFinished;

	public readonly AEvent OnUndoRequested;

	private Card m_Card;

	private EDirection m_Direction;

	private Ball m_Ball;

	private LevelManager m_LevelMgr;

	private UITopPanel m_TopPanel;

	public PlayExecuteState()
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

	private void UpdateUndoInput(Player player)
	{
	}

	public void SetAction(Card card, EDirection dir)
	{
	}

	private void Execute()
	{
	}

	private void HandleAnimationFinished()
	{
	}

	private void HandleUndoClicked()
	{
	}
}
