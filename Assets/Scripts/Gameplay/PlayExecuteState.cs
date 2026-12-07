using System;
using LSTools;
using Rewired;
using UnityEngine;

public class PlayExecuteState : AGameState
{
	public readonly AEvent OnFinished = new AEvent();

	public readonly AEvent OnUndoRequested = new AEvent();

	private Card m_Card;

	private EDirection m_Direction;

	private Ball m_Ball;

	private LevelManager m_LevelMgr;

	private UITopPanel m_TopPanel;

	public PlayExecuteState()
		: base(EGameStateID.PlayExecute)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		if (GolfManager.Instance == null || GolfManager.Instance.Game == null)
		{
			return;
		}
		if (m_LevelMgr == null)
		{
			m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		}
		m_Ball = (m_LevelMgr != null && m_LevelMgr.CurrentLevel != null) ? m_LevelMgr.CurrentLevel.Ball : null;
		GameUIManager uI = GolfManager.Instance.Game.UI;
		if (uI != null)
		{
			m_TopPanel = uI.TopPanel;
			if (m_TopPanel != null)
			{
				m_Binder.Bind(m_TopPanel.OnUndoClicked, HandleUndoClicked);
			}
			if (uI.TouchPanel != null)
			{
				uI.TouchPanel.SetMarkerValid(false);
			}
		}
		Execute();
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Card = null;
		m_Direction = EDirection.None;
		m_Ball = null;
		m_LevelMgr = null;
		m_Binder.Unbind();
	}

	private void UpdateInput()
	{
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if (lastActiveControllerType != ControllerType.Custom)
		{
			Player rewiredPlayer = InputManager.GetRewiredPlayer();
			UpdateUndoInput(rewiredPlayer);
		}
	}

	private void UpdateUndoInput(Player player)
	{
		if (player != null && (player.GetButtonDown(InputManager.ACT_B) || player.GetButtonDown(InputManager.ACT_UNDO)))
		{
			HandleUndoClicked();
		}
	}

	public void SetAction(Card card, EDirection dir)
	{
		m_Card = card;
		m_Direction = dir;
	}

	private void Execute()
	{
		if (m_Ball == null || m_LevelMgr == null)
		{
			OnFinished.Invoke();
			return;
		}
		if (m_Ball.AimVisual != null)
		{
			m_Ball.AimVisual.SetVisible(false);
		}
		UndoData undo = new UndoData(m_Ball.CurrentLogicBlock, m_Card);
		m_LevelMgr.SetCurrentExecutedCard(m_Card);
		m_LevelMgr.AddUndo(undo);
		m_Binder.Bind(m_Ball.OnActionQueueFinished, HandleAnimationFinished);
		m_Ball.Launch(m_Card, m_Direction);
	}

	private void HandleAnimationFinished()
	{
		m_Binder.Unbind(m_Ball.OnActionQueueFinished, HandleAnimationFinished);
		m_LevelMgr.RemoveCard(m_Card, false);
		OnFinished.Invoke();
	}

	private void HandleUndoClicked()
	{
		if (m_Ball != null && m_Ball.CancelExecution())
		{
			if (m_LevelMgr != null)
			{
				m_LevelMgr.RemoveCard(m_Card, true);
			}
			OnUndoRequested.Invoke();
		}
	}
}
