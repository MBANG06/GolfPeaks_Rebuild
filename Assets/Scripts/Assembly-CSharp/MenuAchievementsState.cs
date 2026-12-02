using LSTools;
using Rewired;
using UnityEngine;

public class MenuAchievementsState : AGameState
{
	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnOptionsRequested;

	public readonly AEvent OnQuitRequested;

	private UIMenuAchievementsPanel m_Panel;

	private bool m_ShouldHidePanel;

	public MenuAchievementsState()
		: base(EGameStateID.MenuAchievements)
	{
		OnLevelSelectRequested = new AEvent();
		OnOptionsRequested = new AEvent();
		OnQuitRequested = new AEvent();
		m_ShouldHidePanel = true;
	}

	protected override void HandleEnter(AState prevState)
	{
		MenuUIManager ui = GolfManager.Instance.Menu.UI;
		if (ui != null)
		{
			m_Panel = ui.AchievementsPanel;
			if (m_Panel != null)
			{
				m_Panel.Show();
			}
			if (ui.LevelSelectPanel != null)
			{
				ui.LevelSelectPanel.Hide();
			}
			if (ui.OptionsPanel != null)
			{
				ui.OptionsPanel.Hide();
			}
			AUIMainMenuPanel currentPanel = ui.CurrentPanel;
			if (currentPanel != null)
			{
				currentPanel.SetAchievementsActiveState();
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
			Player player = InputManager.GetRewiredPlayer();
			if (Input.GetKeyDown(KeyCode.Escape) || (player != null && player.GetButtonDown("act_B")))
			{
				GolfManager.PlaySFX(ESFXType.ButtonClick);
				OnLevelSelectRequested.Invoke();
				return;
			}
			if (player != null && (player.GetButtonDown("act_Settings") || player.GetButtonDown("key_1")))
			{
				GolfManager.PlaySFX(ESFXType.ButtonClick);
				OnOptionsRequested.Invoke();
				return;
			}
		}
		UpdateScroll();
	}

	private void UpdateScroll()
	{
		if (InputManager.GetLastActiveControllerType() == ControllerType.Custom || Input.mouseScrollDelta.y != 0f)
		{
			return;
		}
		Player rewiredPlayer = InputManager.GetRewiredPlayer();
		if (rewiredPlayer == null || m_Panel == null || m_Panel.Contents == null)
		{
			return;
		}
		float num = rewiredPlayer.GetAxis("mouse_Scroll");
		if (Mathf.Abs(num) > 0.001f)
		{
			Vector2 anchoredPosition = m_Panel.Contents.anchoredPosition;
			m_Panel.Contents.anchoredPosition = anchoredPosition + Vector2.up * (num * -50f);
		}
	}

	public void SetShouldHidePanel(bool set)
	{
		m_ShouldHidePanel = set;
	}
}
