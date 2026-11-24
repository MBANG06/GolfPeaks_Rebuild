using LSTools;
using Rewired;
using UnityEngine;

public class MenuQuitConfirmState : AGameState
{
	public readonly AEvent OnYesRequested;

	public readonly AEvent OnNoRequested;

	private UIYesNoPanel m_Panel;

	private bool m_OneFrameInputWaitFinished;

	public MenuQuitConfirmState()
		: base(EGameStateID.MenuQuitConfirm)
	{
		OnYesRequested = new AEvent();
		OnNoRequested = new AEvent();
	}

	protected override void HandleEnter(AState prevState)
	{
		m_OneFrameInputWaitFinished = false;
		m_Panel = GolfManager.Instance.Menu.UI.QuitConfirmPanel;
		if (m_Panel != null)
		{
			m_Binder.Bind(m_Panel.OnYesRequested, HandleYesRequested);
			m_Binder.Bind(m_Panel.OnNoRequested, HandleNoRequested);
			m_Panel.Show();
		}
		else
		{
			OnNoRequested.Invoke();
		}
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		if (m_OneFrameInputWaitFinished)
		{
			UpdateInput();
		}
		m_OneFrameInputWaitFinished = true;
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Panel.Hide();
		m_Binder.Unbind();
	}

	private void UpdateInput()
	{
		Player rewiredPlayer = (InputManager.GetLastActiveControllerType() != ControllerType.Custom) ? InputManager.GetRewiredPlayer() : null;
		if (rewiredPlayer != null && rewiredPlayer.GetButtonDown("act_A"))
		{
			HandleYesRequested();
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || (rewiredPlayer != null && rewiredPlayer.GetButtonDown("act_B")))
		{
			HandleNoRequested();
		}
	}

	private void HandleYesRequested()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnYesRequested.Invoke();
	}

	private void HandleNoRequested()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnNoRequested.Invoke();
	}
}
