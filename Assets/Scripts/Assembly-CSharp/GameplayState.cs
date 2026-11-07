using LSTools;
using Rewired;
using System;using System.Collections.Generic;using UnityEngine;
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
		InitializeUI();
		StartGame();
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		//IL_0016: Expected I4, but got I8
		m_CurrentCard = null;
		m_CurrentDirection = EDirection.None;
		m_Binder.Unbind();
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
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if (lastActiveControllerType != ControllerType.Custom)
		{
			Player rewiredPlayer = InputManager.GetRewiredPlayer();
			UpdateRestartInput(rewiredPlayer);
			UpdateBackInput(rewiredPlayer);
		}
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
		UndoLastMove();
		StartTurn();
	}

	private void HandleVictory()
	{
	}

	private void HandleForcedUndoRequested()
	{
	}

	private void HandleRestartRequested()
	{
		FiniteStateMachine fSM = FSM;
		if (fSM.CurrentStateId != 124)
		{
			GolfManager.PlaySFX(ESFXType.Restart);
			OnRestartRequested.Invoke();
		}
	}

	private void HandleLevelSelectRequested()
	{
	}

	private void HandleMenuTransitionFinished()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)data);
	}

	private void HandleNextLevelRequested()
	{
		OnNextLevelRequested.Invoke();
	}

	private void HandleNextWorldRequested()
	{
		OnNextWorldRequested.Invoke();
	}

	private void HandleCreditsRequested()
	{
		OnCreditsRequested.Invoke();
	}
}
