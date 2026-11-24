using System;
using LSTools;
using Rewired;

public class PlayForceUndoState : AGameState
{
	public readonly AEvent OnFinished = new AEvent();

	private ABlock m_InitialPosition;

	private Card m_Card;

	private EDirection m_Direction;

	private UITutorialPanel m_TutorialPanel;

	private UITopPanel m_TopPanel;

	public PlayForceUndoState()
		: base(EGameStateID.PlayForceUndo)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		GameUIManager uI = GolfManager.Instance.Game.UI;
		m_TopPanel = uI.TopPanel;
		m_TutorialPanel = uI.TutorialPanel;
		m_Binder.Bind(m_TopPanel.OnUndoClicked, HandleUndoClicked);
		m_TutorialPanel.SetUndoPanelVisibility(true);
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Binder.Unbind();
		m_TutorialPanel.SetUndoPanelVisibility(false);
		m_Binder.Unbind(m_TopPanel.OnUndoClicked, HandleUndoClicked);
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
