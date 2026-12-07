using System;
using System.Collections.Generic;
using LSTools;
using Rewired;
using UnityEngine;

public class PlaySelectState : AGameState
{
	public readonly AEvent<Card, EDirection> OnFinished = new AEvent<Card, EDirection>();

	public readonly AEvent OnUndoRequested = new AEvent();

	private Card m_CurrentCard;

	private EDirection m_CurrentDirection = EDirection.None;

	private LevelManager m_LevelMgr;

	private UIHandPanel m_HandPanel;

	private UIGameTouchPanel m_TouchPanel;

	private OptionsManager m_Options;

	private UITopPanel m_TopPanel;

	private Card m_ActiveHintCard;

	private EDirection m_ActiveHintDirection;

	public PlaySelectState()
		: base(EGameStateID.PlaySelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		if (GolfManager.Instance == null || GolfManager.Instance.Game == null)
		{
			return;
		}
		GameUIManager uI = GolfManager.Instance.Game.UI;
		m_HandPanel = (uI != null) ? uI.HandPanel : null;
		m_Options = GolfManager.Instance.Options;
		m_TouchPanel = (uI != null) ? uI.TouchPanel : null;
		m_TopPanel = (uI != null) ? uI.TopPanel : null;
		m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		if (m_TouchPanel != null)
		{
			m_Binder.Bind(m_TouchPanel.OnDirectionChanged, HandleDirectionSelected);
			m_Binder.Bind(m_TouchPanel.OnAimStarted, HandleAimStarted);
			m_Binder.Bind(m_TouchPanel.OnLaunchRequested, HandleLaunchRequested);
		}
		if (m_HandPanel != null)
		{
			m_Binder.Bind(m_HandPanel.OnCardClicked, HandleCardClicked);
		}
		if (m_TopPanel != null)
		{
			m_Binder.Bind(m_TopPanel.OnUndoClicked, HandleUndoClicked);
			m_Binder.Bind(m_TopPanel.OnHintClicked, HandleHintClicked);
		}
		if (m_ActiveHintCard != null)
		{
			if (m_LevelMgr != null && m_LevelMgr.CurrentCards != null && m_LevelMgr.CurrentCards.Contains(m_ActiveHintCard))
			{
				HandleCardClicked(m_ActiveHintCard, skipSFX: true);
				if (m_HandPanel != null)
				{
					m_HandPanel.SetHintCard(m_ActiveHintCard);
				}
				HandleDirectionSelected(m_ActiveHintDirection, canLaunch: true);
				Ball ball = m_LevelMgr.CurrentLevel != null ? m_LevelMgr.CurrentLevel.Ball : null;
				if (ball != null && ball.AimVisual != null)
				{
					ball.AimVisual.SetHintMode(true);
				}
			}
			else
			{
				ClearActiveHintVisuals();
			}
		}
		else
		{
			HandleDirectionSelected(m_CurrentDirection, false);
		}
		if (m_LevelMgr != null)
		{
			m_Binder.Bind(m_LevelMgr.OnUndoPerformed, HandleUndoPerformed);
			if (m_CurrentCard == null)
			{
				HandleCardClicked(0, m_LevelMgr.TotalMoveCountInLevel == 0);
			}
		}
		if (GolfManager.Instance.Boosters != null)
		{
			m_Binder.Bind(GolfManager.Instance.Boosters.OnInventoryUpdated, RefreshBoosterButtons);
		}
		if (m_TouchPanel != null)
		{
			m_TouchPanel.SetMarkerValid(m_CurrentCard != null);
		}
		RefreshBoosterButtons();
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		bool preservingForSkipConfirm = nextState != null && nextState.Id == (int)EGameStateID.PlaySkipConfirm;
		if (!preservingForSkipConfirm)
		{
			ClearActiveHintVisuals();
			m_CurrentCard = null;
			m_CurrentDirection = EDirection.None;
		}
		if (m_TopPanel != null)
		{
			bool completed = GolfManager.Instance != null && m_LevelMgr != null && m_LevelMgr.CurrentLevel != null && m_LevelMgr.CurrentLevel.Data != null && m_LevelMgr.CurrentLevel.Data.IsCompleted();
			m_TopPanel.SetBoosterButtonsState(allowInteraction: false, hintAlreadyActive: false, isLevelAlreadyCompleted: completed);
			m_TopPanel.HideHintFeedback();
		}
		m_LevelMgr = null;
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
		if (player == null)
		{
			return;
		}
		EDirection dir;
		if (type == ControllerType.Joystick)
		{
			dir = InputManager.GetLStickDirection();
			if (dir == EDirection.None)
			{
				return;
			}
		}
		else if (player.GetButtonDown(InputManager.ACT_UP))
		{
			dir = EDirection.NW;
		}
		else if (player.GetButtonDown(InputManager.ACT_RIGHT))
		{
			dir = EDirection.NE;
		}
		else if (player.GetButtonDown(InputManager.ACT_DOWN))
		{
			dir = EDirection.SE;
		}
		else
		{
			if (!player.GetButtonDown(InputManager.ACT_LEFT))
			{
				return;
			}
			dir = EDirection.SW;
		}
		if (m_Options != null && m_Options.PullControls)
		{
			switch (dir)
			{
			case EDirection.NE:
				dir = EDirection.SW;
				break;
			case EDirection.SE:
				dir = EDirection.NW;
				break;
			case EDirection.SW:
				dir = EDirection.NE;
				break;
			default:
				dir = EDirection.SE;
				break;
			}
		}
		HandleDirectionSelected(dir);
	}

	private void UpdateCardInput(Player player)
	{
		if (player == null)
		{
			return;
		}
		int offset;
		if (player.GetButtonDown(InputManager.ACT_LB))
		{
			offset = -1;
		}
		else
		{
			if (!player.GetButtonDown(InputManager.ACT_RB))
			{
				return;
			}
			offset = 1;
		}
		ChangeCardSelection(offset);
	}

	private void ChangeCardSelection(int offset)
	{
		if (m_CurrentCard == null)
		{
			HandleCardClicked(0, true);
		}
		else if (m_HandPanel != null)
		{
			int num = m_HandPanel.SortedCards.IndexOf(m_CurrentCard) + offset;
			if (num < 0)
			{
				num = m_HandPanel.SortedCards.Count - 1;
			}
			else if (num >= m_HandPanel.SortedCards.Count)
			{
				num = 0;
			}
			HandleCardClicked(num, false);
		}
	}

	private void UpdateUndoInput(Player player)
	{
		if (player != null && (player.GetButtonDown(InputManager.ACT_B) || player.GetButtonDown(InputManager.ACT_UNDO)))
		{
			OnUndoRequested.Invoke();
		}
	}

	private void UpdateExecuteInput(Player player)
	{
		if (player != null && player.GetButtonDown(InputManager.ACT_A))
		{
			HandleLaunchRequested();
		}
	}

	private void CheckCardAutoSelect()
	{
		if (m_LevelMgr != null && (m_LevelMgr.CurrentCards.Count == 1 || CheckIfHandCardsAreIdentical()))
		{
			HandleCardClicked(0, false);
		}
	}

	private bool CheckIfHandCardsAreIdentical()
	{
		if (m_LevelMgr == null)
		{
			return true;
		}
		List<Card> currentCards = m_LevelMgr.CurrentCards;
		if (currentCards.Count < 1)
		{
			return false;
		}
		Card card = currentCards[0];
		for (int i = 1; i < currentCards.Count; i++)
		{
			Card card2 = currentCards[i];
			if (card == null || card2 == null || Card.CardSorter.CompareDefault(card, card2, false) != 0)
			{
				return false;
			}
		}
		return true;
	}

	private void HandleCardClicked(int i, bool skipSFX)
	{
		if (m_HandPanel != null && i >= 0 && m_HandPanel.SortedCards != null && i < m_HandPanel.SortedCards.Count)
		{
			HandleCardClicked(m_HandPanel.SortedCards[i], skipSFX);
		}
	}

	private void HandleCardClicked(Card card)
	{
		HandleCardClicked(card, false);
	}

	public void HandleCardClicked(Card card, bool skipSFX)
	{
		if (card != m_CurrentCard)
		{
			m_CurrentCard = card;
			if (m_HandPanel != null)
			{
				m_HandPanel.SelectCard(card, skipSFX);
			}
		}
		if (m_TouchPanel != null)
		{
			m_TouchPanel.SetMarkerValid(m_CurrentCard != null);
		}
	}

	private void HandleDirectionSelected(EDirection dir, bool canLaunch = true)
	{
		m_CurrentDirection = dir;
		if (m_LevelMgr != null && m_LevelMgr.CurrentLevel != null)
		{
			Ball ball = m_LevelMgr.CurrentLevel.Ball;
			if (ball != null && ball.AimVisual != null)
			{
				bool isHintDir = m_ActiveHintCard != null && dir == m_ActiveHintDirection;
				ball.AimVisual.SetHintMode(isHintDir);
				ball.AimVisual.SetDirection(m_CurrentDirection);
				ball.AimVisual.SetVisible(dir != EDirection.None && canLaunch);
			}
		}
	}

	private void HandleUndoClicked()
	{
		OnUndoRequested.Invoke();
	}

	private void HandleUndoPerformed(UndoData undoData)
	{
		ClearActiveHintVisuals();
		RefreshBoosterButtons();
	}

	private void HandleHintClicked()
	{
		if (m_ActiveHintCard != null || m_LevelMgr == null || m_LevelMgr.CurrentLevel == null)
		{
			return;
		}
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;
		if (boosters == null || !boosters.HasBooster(EBoosterType.Hint))
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
			return;
		}

		LevelHintSolver.HintResult result = LevelHintSolver.Solve(m_LevelMgr.CurrentLevel, m_LevelMgr.CurrentCards);
		if (!result.Found || result.CardIndex < 0 || result.CardIndex >= m_LevelMgr.CurrentCards.Count)
		{
			GolfManager.PlaySFX(ESFXType.CardInvalid);
			if (m_TopPanel != null)
			{
				bool canUndo = m_LevelMgr.CurrentUndoStack != null && m_LevelMgr.CurrentUndoStack.Count > 0;
				m_TopPanel.ShowHintDeadEndFeedback(canUndo);
			}
			return;
		}

		Card hintCard = m_LevelMgr.CurrentCards[result.CardIndex];
		m_ActiveHintCard = hintCard;
		m_ActiveHintDirection = result.Direction;

		if (!boosters.TryConsumeBooster(EBoosterType.Hint))
		{
			m_ActiveHintCard = null;
			m_ActiveHintDirection = EDirection.None;
			return;
		}

		if (m_TopPanel != null)
		{
			m_TopPanel.HideHintFeedback();
		}
		HandleCardClicked(hintCard, skipSFX: false);
		if (m_HandPanel != null)
		{
			m_HandPanel.SetHintCard(hintCard);
		}
		HandleDirectionSelected(m_ActiveHintDirection, canLaunch: true);
		Ball ball = m_LevelMgr.CurrentLevel.Ball;
		if (ball != null && ball.AimVisual != null)
		{
			ball.AimVisual.SetHintMode(true);
		}
		RefreshBoosterButtons();
	}

	private void ClearActiveHintVisuals()
	{
		m_ActiveHintCard = null;
		m_ActiveHintDirection = EDirection.None;
		if (m_HandPanel != null)
		{
			m_HandPanel.ClearHintCard();
		}
		if (m_LevelMgr != null && m_LevelMgr.CurrentLevel != null && m_LevelMgr.CurrentLevel.Ball != null && m_LevelMgr.CurrentLevel.Ball.AimVisual != null)
		{
			m_LevelMgr.CurrentLevel.Ball.AimVisual.SetHintMode(false);
		}
	}

	private void RefreshBoosterButtons()
	{
		if (m_TopPanel == null || m_LevelMgr == null || m_LevelMgr.CurrentLevel == null || m_LevelMgr.CurrentLevel.Data == null)
		{
			return;
		}
		bool completed = m_LevelMgr.CurrentLevel.Data.IsCompleted();
		m_TopPanel.SetBoosterButtonsState(allowInteraction: true, hintAlreadyActive: m_ActiveHintCard != null, isLevelAlreadyCompleted: completed);
	}

	private void HandleAimStarted()
	{
	}

	private void HandleLaunchRequested()
	{
		if (m_CurrentCard != null && m_CurrentDirection != EDirection.None)
		{
			OnFinished.Invoke(m_CurrentCard, m_CurrentDirection);
			if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
			{
				GolfManager.Instance.Vibrations.MediumImpact();
			}
		}
		else if (m_HandPanel != null)
		{
			m_HandPanel.FlashInvalid();
		}
	}
}
