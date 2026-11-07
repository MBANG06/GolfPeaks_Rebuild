using LSTools;
using Rewired;
using System;
public class PlayForceUndoState : AGameState
{
	public readonly AEvent OnFinished;

	private ABlock m_InitialPosition;

	private Card m_Card;

	private EDirection m_Direction;

	private UITutorialPanel m_TutorialPanel;

	private UITopPanel m_TopPanel;

	public PlayForceUndoState()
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

	private void HandleUndoClicked()
	{
		OnFinished.Invoke();
	}
}
