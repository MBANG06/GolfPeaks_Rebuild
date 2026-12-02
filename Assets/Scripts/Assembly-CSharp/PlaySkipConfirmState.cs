using LSTools;
using Rewired;
using UnityEngine;

public class PlaySkipConfirmState : AGameState
{
	public readonly AEvent OnYesRequested = new AEvent();

	public readonly AEvent OnNoRequested = new AEvent();

	private UIYesNoPanel m_Panel;

	private bool m_OneFrameInputWaitFinished;

	public PlaySkipConfirmState()
		: base(EGameStateID.PlaySkipConfirm)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		m_OneFrameInputWaitFinished = false;
		GameUIManager ui = GolfManager.Instance != null && GolfManager.Instance.Game != null ? GolfManager.Instance.Game.UI : null;
		if (ui != null && ui.TouchPanel != null)
		{
			ui.TouchPanel.SetMarkerValid(false);
		}
		m_Panel = ui != null ? ui.SkipConfirmPanel : null;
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
		if (m_Panel != null)
		{
			m_Panel.Hide();
		}
		m_Binder.Unbind();
	}

	private void UpdateInput()
	{
		Player rewiredPlayer = (InputManager.GetLastActiveControllerType() != ControllerType.Custom) ? InputManager.GetRewiredPlayer() : null;
		if (rewiredPlayer != null && rewiredPlayer.GetButtonDown(InputManager.ACT_A))
		{
			HandleYesRequested();
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape) || (rewiredPlayer != null && rewiredPlayer.GetButtonDown(InputManager.ACT_B)))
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
