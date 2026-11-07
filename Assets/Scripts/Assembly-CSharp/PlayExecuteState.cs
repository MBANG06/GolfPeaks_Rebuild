using LSTools;
using Rewired;
using System;using UnityEngine;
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
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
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
	}

	public void SetAction(Card card, EDirection dir)
	{
		m_Card = card;
		m_Direction = dir;
	}

	private void Execute()
	{
	}

	private void HandleAnimationFinished()
	{
	}

	private void HandleUndoClicked()
	{
		if (m_Ball.CancelExecution())
		{
			m_LevelMgr.RemoveCard(m_Card, force: true);
			OnUndoRequested.Invoke();
		}
	}
}
