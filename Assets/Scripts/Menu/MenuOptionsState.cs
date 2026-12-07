using LSTools;
using Rewired;
using UnityEngine;

public class MenuOptionsState : AGameState
{
	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnQuitRequested;

	private UIMenuOptionsPanel m_Panel;

	private MenuClearSaveState m_ClearSaveState;

	private bool m_ShouldHidePanel;

	public MenuOptionsState()
		: base(EGameStateID.MenuOptions)
	{
		OnLevelSelectRequested = new AEvent();
		OnQuitRequested = new AEvent();
		m_ShouldHidePanel = true;
		m_ClearSaveState = new MenuClearSaveState();
		FSM.AddState(m_ClearSaveState);
	}

	protected override void HandleEnter(AState prevState)
	{
		MenuUIManager ui = (GolfManager.Instance != null && GolfManager.Instance.Menu != null) ? GolfManager.Instance.Menu.UI : null;
		if (ui != null)
		{
			m_Panel = ui.OptionsPanel;
			if (m_Panel != null)
			{
				m_Binder.Bind(m_Panel.OnClearSaveRequested, HandleClearSavePopupRequested);
				m_Panel.Show();
			}
			if (ui.LevelSelectPanel != null)
			{
				ui.LevelSelectPanel.Hide();
			}
			if (ui.AchievementsPanel != null)
			{
				ui.AchievementsPanel.Hide();
			}
			AUIMainMenuPanel currentPanel = ui.CurrentPanel;
			if (currentPanel != null)
			{
				currentPanel.SetLevelSelectButtonVisible();
			}
		}
	}

	protected override void HandleUpdate()
	{
		bool hadChildState = FSM.GetCurrentState() != null;
		base.HandleUpdate();
		if (!hadChildState && FSM.GetCurrentState() == null)
		{
			UpdateInput();
		}
	}

	protected override void HandleLeave(AState nextState)
	{
		if (FSM.GetCurrentState() != null)
		{
			FSM.Reset();
		}
		if (m_ShouldHidePanel && m_Panel != null)
		{
			m_Panel.Hide();
		}
		m_ShouldHidePanel = true;
		m_Binder.Unbind();
	}

	private void UpdateInput()
	{
		if (InputManager.GetLastActiveControllerType() != ControllerType.Custom)
		{
			UpdateLevelSelectInput(InputManager.GetRewiredPlayer());
		}
		UpdateScroll();
	}

	private void UpdateScroll()
	{
		if (InputManager.GetLastActiveControllerType() == ControllerType.Custom)
		{
			return;
		}
		if (Input.mouseScrollDelta.y != 0f)
		{
			return;
		}
		Player rewiredPlayer = InputManager.GetRewiredPlayer();
		if (rewiredPlayer == null || m_Panel == null || m_Panel.Contents == null)
		{
			return;
		}
		float num = rewiredPlayer.GetAxis("mouse_Scroll");
		Vector2 anchoredPosition = m_Panel.Contents.anchoredPosition;
		m_Panel.Contents.anchoredPosition = anchoredPosition + Vector2.up * (num * -50f);
	}

	private void UpdateLevelSelectInput(Player player)
	{
		if (Input.GetKeyDown(KeyCode.Escape) || (player != null && (player.GetButtonDown("act_Settings") || player.GetButtonDown("key_1"))))
		{
			HandleLevelSelectInputRequested();
		}
	}

	private void UpdateQuitInput()
	{
	}

	private void HandleLevelSelectInputRequested()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnLevelSelectRequested.Invoke();
	}

	public void SetShouldHidePanel(bool set)
	{
		m_ShouldHidePanel = set;
	}

	protected void HandleClearSavePopupRequested()
	{
		m_Binder.Bind(m_ClearSaveState.OnYesRequested, HandleClearSaveYesRequested);
		m_Binder.Bind(m_ClearSaveState.OnNoRequested, HandleClearSaveNoRequested);
		FSM.TransitionTo(m_ClearSaveState);
	}

	protected void HandleClearSaveYesRequested()
	{
		m_Binder.Unbind(m_ClearSaveState.OnYesRequested, HandleClearSaveYesRequested);
		m_Binder.Unbind(m_ClearSaveState.OnNoRequested, HandleClearSaveNoRequested);
		GolfManager golfManager = GolfManager.Instance;
		if (golfManager != null)
		{
			if (golfManager.Save != null)
			{
				golfManager.Save.ClearSaveData();
			}
			golfManager.ForceReinitialization();
		}
	}

	protected void HandleClearSaveNoRequested()
	{
		m_Binder.Unbind(m_ClearSaveState.OnYesRequested, HandleClearSaveYesRequested);
		m_Binder.Unbind(m_ClearSaveState.OnNoRequested, HandleClearSaveNoRequested);
		FSM.Reset();
		if (m_Panel != null)
		{
			m_Panel.ResetSelectionToClearSave();
		}
	}
}
