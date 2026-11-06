using LSTools;
using Rewired;

public class GameplayState : AGameState
{
	public readonly AEvent OnRestartRequested;

	public readonly AEvent OnNextLevelRequested;

	public readonly AEvent<LevelData> OnLevelRequested;

	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnNextWorldRequested;

	public readonly AEvent OnCreditsRequested;

	private PlaySelectState m_SelectState;

	private PlayExecuteState m_ExecuteState;

	private PlayVictoryState m_VictoryState;

	private PlayForceUndoState m_ForceUndoState;

	private PlayMenuTransitionState m_MenuTransitionState;

	private LevelManager m_LevelMgr;

	private UITopPanel m_TopPanel;

	private Card m_CurrentCard;

	private EDirection m_CurrentDirection;

	public GameplayState()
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

	private void InitializeUI()
	{
	}

	private void EnterForceUndo()
	{
	}

	private void UndoLastMove()
	{
	}

	private void UpdateInput()
	{
	}

	private void UpdateRestartInput(Player player)
	{
	}

	private void UpdateBackInput(Player player)
	{
	}

	private void StartGame()
	{
	}

	private void StartTurn()
	{
	}

	private void HandleSelectionFinished(Card card, EDirection dir)
	{
	}

	private void HandleExecutionFinished()
	{
	}

	private void HandleExecutionUndoRequested()
	{
	}

	private void HandleVictory()
	{
	}

	private void HandleForcedUndoRequested()
	{
	}

	private void HandleRestartRequested()
	{
	}

	private void HandleLevelSelectRequested()
	{
	}

	private void HandleMenuTransitionFinished()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}

	private void HandleNextLevelRequested()
	{
	}

	private void HandleNextWorldRequested()
	{
	}

	private void HandleCreditsRequested()
	{
	}
}
