using LSTools;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuClearSaveState : AGameState
{
	public readonly AEvent OnYesRequested;

	public readonly AEvent OnNoRequested;

	private UIYesNoPanel m_Panel;

	private bool m_OneFrameInputWaitFinished;

	private bool m_HasResponded;

	private bool m_PendingCancel;

	public MenuClearSaveState()
		: base(EGameStateID.MenuClearSave)
	{
		OnYesRequested = new AEvent();
		OnNoRequested = new AEvent();
	}

	protected override void HandleEnter(AState prevState)
	{
		m_OneFrameInputWaitFinished = false;
		m_HasResponded = false;
		m_PendingCancel = false;
		MenuUIManager ui = (GolfManager.Instance != null && GolfManager.Instance.Menu != null) ? GolfManager.Instance.Menu.UI : null;
		m_Panel = (ui != null) ? ui.ClearSavePanel : null;
		if (m_Panel != null)
		{
			m_Binder.Bind(m_Panel.OnYesRequested, HandleYesRequested);
			m_Binder.Bind(m_Panel.OnNoRequested, HandleNoRequested);
			m_Panel.Show();
		}
		else
		{
			m_PendingCancel = true;
		}
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		if (m_HasResponded)
		{
			return;
		}
		if (m_PendingCancel)
		{
			m_PendingCancel = false;
			OnNoRequested.Invoke();
			return;
		}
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
		if (rewiredPlayer != null && rewiredPlayer.GetButtonDown("act_A"))
		{
			if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
			{
				HandleYesRequested();
				return;
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape) || (rewiredPlayer != null && rewiredPlayer.GetButtonDown("act_B")))
		{
			HandleNoRequested();
		}
	}

	private void HandleYesRequested()
	{
		if (m_HasResponded)
		{
			return;
		}
		m_HasResponded = true;
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnYesRequested.Invoke();
	}

	private void HandleNoRequested()
	{
		if (m_HasResponded)
		{
			return;
		}
		m_HasResponded = true;
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnNoRequested.Invoke();
	}
}
