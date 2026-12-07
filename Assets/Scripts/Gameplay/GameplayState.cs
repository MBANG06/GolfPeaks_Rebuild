using LSTools;
using Rewired;
using System;
using System.Collections.Generic;
using UnityEngine;
public class GameplayState : AGameState
{
	public readonly AEvent OnRestartRequested = new AEvent();

	public readonly AEvent OnNextLevelRequested = new AEvent();

	public readonly AEvent<LevelData> OnLevelRequested = new AEvent<LevelData>();

	public readonly AEvent OnLevelSelectRequested = new AEvent();

	public readonly AEvent OnNextWorldRequested = new AEvent();

	public readonly AEvent OnCreditsRequested = new AEvent();

	private PlaySelectState m_SelectState;

	private PlayExecuteState m_ExecuteState;

	private PlayVictoryState m_VictoryState;

	private PlayForceUndoState m_ForceUndoState;

	private PlayMenuTransitionState m_MenuTransitionState;

	private PlaySkipConfirmState m_SkipConfirmState;

	private LevelManager m_LevelMgr;

	private UITopPanel m_TopPanel;

	private Card m_CurrentCard;

	private EDirection m_CurrentDirection;

	public GameplayState()
		: base(EGameStateID.Gameplay)
	{
		m_SelectState = new PlaySelectState();
		FSM.AddState(m_SelectState);
		m_ExecuteState = new PlayExecuteState();
		FSM.AddState(m_ExecuteState);
		m_VictoryState = new PlayVictoryState();
		FSM.AddState(m_VictoryState);
		m_ForceUndoState = new PlayForceUndoState();
		FSM.AddState(m_ForceUndoState);
		m_MenuTransitionState = new PlayMenuTransitionState();
		FSM.AddState(m_MenuTransitionState);
		m_SkipConfirmState = new PlaySkipConfirmState();
		FSM.AddState(m_SkipConfirmState);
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
		m_CurrentCard = null;
		m_CurrentDirection = EDirection.None;
		m_Binder.Unbind();
	}

	private void InitializeUI()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Game != null)
		{
			GameUIManager uI = GolfManager.Instance.Game.UI;
			if (uI != null)
			{
				m_TopPanel = uI.TopPanel;
				if (m_TopPanel != null)
				{
					m_Binder.Bind(m_TopPanel.OnBackClicked, HandleLevelSelectRequested);
					m_Binder.Bind(m_TopPanel.OnRestartClicked, HandleRestartRequested);
					m_Binder.Bind(m_TopPanel.OnSkipClicked, HandleSkipRequested);
					m_TopPanel.Show();
				}
				if (uI.HandPanel != null)
				{
					uI.HandPanel.Show();
				}
				if (uI.VictoryPanel != null)
				{
					uI.VictoryPanel.Hide();
				}
				if (uI.SkipConfirmPanel != null)
				{
					uI.SkipConfirmPanel.Hide();
				}
			}
		}
	}

	private void EnterForceUndo()
	{
		m_Binder.Bind(m_ForceUndoState.OnFinished, HandleForcedUndoRequested);
		FSM.TransitionTo(m_ForceUndoState);
	}

	private void UndoLastMove()
	{
		if (m_LevelMgr != null && m_LevelMgr.CurrentUndoStack != null && m_LevelMgr.CurrentUndoStack.Count > 0)
		{
			UndoData undoData = m_LevelMgr.CurrentUndoStack.Peek();
			m_LevelMgr.UndoLastMove();
			m_SelectState.HandleCardClicked(undoData.Card, true);
		}
	}

	private void UpdateInput()
	{
		int stateId = FSM.CurrentStateId;
		if (stateId == (int)EGameStateID.PlaySkipConfirm || stateId == (int)EGameStateID.PlayVictoryState || stateId == (int)EGameStateID.PlayMenuTransitionState)
		{
			return;
		}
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
		if (player != null && (player.GetButtonDown("act_Y") || player.GetButtonDown("act_Restart")))
		{
			HandleRestartRequested();
		}
	}

	private void UpdateBackInput(Player player)
	{
		if (player != null && player.GetButtonDown("act_Start"))
		{
			HandleLevelSelectRequested();
		}
	}

	private void StartGame()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Game != null)
		{
			m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		}
		StartTurn();
	}

	private void StartTurn()
	{
		m_Binder.Bind(m_SelectState.OnUndoRequested, UndoLastMove);
		m_Binder.Bind(m_SelectState.OnFinished, HandleSelectionFinished);
		FSM.TransitionTo(m_SelectState);
	}

	private void HandleSelectionFinished(Card card, EDirection dir)
	{
		m_Binder.Unbind(m_SelectState.OnUndoRequested, UndoLastMove);
		m_Binder.Unbind(m_SelectState.OnFinished, HandleSelectionFinished);
		m_Binder.Bind(m_ExecuteState.OnFinished, HandleExecutionFinished);
		m_Binder.Bind(m_ExecuteState.OnUndoRequested, HandleExecutionUndoRequested);
		m_CurrentCard = card;
		m_CurrentDirection = dir;
		m_ExecuteState.SetAction(card, dir);
		FSM.TransitionTo(m_ExecuteState);
	}

	private void HandleExecutionFinished()
	{
		m_Binder.Unbind(m_ExecuteState.OnFinished, HandleExecutionFinished);
		m_Binder.Unbind(m_ExecuteState.OnUndoRequested, HandleExecutionUndoRequested);
		m_CurrentCard = null;
		Level currentLevel = m_LevelMgr.CurrentLevel;
		if (currentLevel.IsCompleted)
		{
			HandleVictory();
			return;
		}
		Ball ball = currentLevel.Ball;
		if (!ball.IsOutOfBounds && m_LevelMgr.CurrentCards.Count != 0)
		{
			StartTurn();
			return;
		}
		EnterForceUndo();
	}

	private void HandleExecutionUndoRequested()
	{
		m_Binder.Unbind(m_ExecuteState.OnFinished, HandleExecutionFinished);
		m_Binder.Unbind(m_ExecuteState.OnUndoRequested, HandleExecutionUndoRequested);
		UndoLastMove();
		StartTurn();
	}

	private void HandleVictory()
	{
		m_Binder.Bind(m_VictoryState.OnNextLevelRequested, HandleNextLevelRequested);
		m_Binder.Bind(m_VictoryState.OnLevelRequested, HandleLevelRequested);
		m_Binder.Bind(m_VictoryState.OnLevelSelectRequested, HandleLevelSelectRequested);
		m_Binder.Bind(m_VictoryState.OnNextWorldRequested, HandleNextWorldRequested);
		m_Binder.Bind(m_VictoryState.OnCreditsRequested, HandleCreditsRequested);
		FSM.TransitionTo(m_VictoryState);
	}

	private void HandleSkipRequested()
	{
		if (FSM.CurrentStateId != (int)EGameStateID.PlaySelect)
		{
			return;
		}
		if (m_LevelMgr == null || m_LevelMgr.CurrentLevel == null || m_LevelMgr.CurrentLevel.Data == null)
		{
			return;
		}
		if (m_LevelMgr.CurrentLevel.Data.IsCompleted())
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
			return;
		}
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;
		if (boosters == null || !boosters.HasBooster(EBoosterType.SkipLevel))
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		m_Binder.Bind(m_SkipConfirmState.OnYesRequested, HandleSkipConfirmed);
		m_Binder.Bind(m_SkipConfirmState.OnNoRequested, HandleSkipCancelled);
		FSM.TransitionTo(m_SkipConfirmState);
	}

	private void HandleSkipConfirmed()
	{
		m_Binder.Unbind(m_SkipConfirmState.OnYesRequested, HandleSkipConfirmed);
		m_Binder.Unbind(m_SkipConfirmState.OnNoRequested, HandleSkipCancelled);
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;
		if (boosters != null && boosters.TryConsumeBooster(EBoosterType.SkipLevel))
		{
			if (m_LevelMgr != null)
			{
				m_LevelMgr.SetCurrentLevelCompleted();
			}
			HandleVictory();
		}
		else
		{
			StartTurn();
		}
	}

	private void HandleSkipCancelled()
	{
		m_Binder.Unbind(m_SkipConfirmState.OnYesRequested, HandleSkipConfirmed);
		m_Binder.Unbind(m_SkipConfirmState.OnNoRequested, HandleSkipCancelled);
		StartTurn();
	}

	private void HandleForcedUndoRequested()
	{
		m_Binder.Unbind(m_ForceUndoState.OnFinished, HandleForcedUndoRequested);
		UndoLastMove();
		StartTurn();
	}

	private void HandleRestartRequested()
	{
		int stateId = FSM.CurrentStateId;
		if (stateId != (int)EGameStateID.PlayVictoryState && stateId != (int)EGameStateID.PlayMenuTransitionState)
		{
			GolfManager.PlaySFX(ESFXType.Restart);
			OnRestartRequested.Invoke();
		}
	}

	private void HandleLevelSelectRequested()
	{
		if (FSM.CurrentStateId == (int)EGameStateID.PlayMenuTransitionState)
		{
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		m_Binder.Bind(m_MenuTransitionState.OnFinished, HandleMenuTransitionFinished);
		FSM.TransitionTo(m_MenuTransitionState);
	}

	private void HandleMenuTransitionFinished()
	{
		m_Binder.Unbind(m_MenuTransitionState.OnFinished, HandleMenuTransitionFinished);
		OnLevelSelectRequested.Invoke();
	}

	private void HandleLevelRequested(LevelData data)
	{
		OnLevelRequested.Invoke(data);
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
