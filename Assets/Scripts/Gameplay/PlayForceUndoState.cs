using System;
using LSTools;
using Rewired;

public class PlayForceUndoState : AGameState
{
	public readonly AEvent OnFinished = new AEvent();

	private UITutorialPanel m_TutorialPanel;

	private UITopPanel m_TopPanel;

	public PlayForceUndoState()
		: base(EGameStateID.PlayForceUndo)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		GameUIManager uI = (GolfManager.Instance != null && GolfManager.Instance.Game != null) ? GolfManager.Instance.Game.UI : null;
		if (uI != null)
		{
			m_TopPanel = uI.TopPanel;
			m_TutorialPanel = uI.TutorialPanel;
			if (m_TopPanel != null)
			{
				m_Binder.Bind(m_TopPanel.OnUndoClicked, HandleUndoClicked);
			}
			if (m_TutorialPanel != null)
			{
				m_TutorialPanel.SetUndoPanelVisibility(true);
			}
		}
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Binder.Unbind();
		if (m_TutorialPanel != null)
		{
			m_TutorialPanel.SetUndoPanelVisibility(false);
		}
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
			OnFinished.Invoke();
		}
	}

	private void HandleUndoClicked()
	{
		OnFinished.Invoke();
	}
}
