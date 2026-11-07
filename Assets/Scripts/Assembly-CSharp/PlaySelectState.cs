using LSTools;
using Rewired;
using System;using System.Collections.Generic;using UnityEngine;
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

	private void UpdateInput()
	{
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if (lastActiveControllerType != ControllerType.Custom)
		{
			Player rewiredPlayer = InputManager.GetRewiredPlayer();
			UpdateDirectionInput(rewiredPlayer, lastActiveControllerType);
			UpdateCardInput(rewiredPlayer);
			UpdateUndoInput(rewiredPlayer);
			UpdateExecuteInput(rewiredPlayer);
		}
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
		HandleCardClicked(card, skipSFX: false);
	}

	public void HandleCardClicked(Card card, bool skipSFX)
	{
		if (card != m_CurrentCard)
		{
			m_CurrentCard = card;
			m_HandPanel.SelectCard(card, skipSFX);
		}
		if (m_TouchPanel != null)
		{
			bool flag = m_CurrentCard == null;
			bool markerValid = !flag;
			m_TouchPanel.SetMarkerValid(markerValid);
		}
	}

	private void HandleDirectionSelected(EDirection dir, bool canLaunch = true)
	{
	}

	private void HandleUndoClicked()
	{
		OnUndoRequested.Invoke();
	}

	private void HandleAimStarted()
	{
	}

	private void HandleLaunchRequested()
	{
	}
}
