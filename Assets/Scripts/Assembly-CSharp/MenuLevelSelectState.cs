using LSTools;
using Rewired;
using System;using System.Runtime.CompilerServices;using UnityEngine;
public class MenuLevelSelectState : AGameState
{
	public readonly AEvent<LevelData> OnLevelRequested;

	public readonly AEvent OnOptionsRequested;

	public readonly AEvent OnQuitRequested;

	private UILevelSelectPanel m_Panel;

	private bool m_ShouldHidePanel;

	private const float SCROLL_SENSITIVITY = 0.5f;

	public MenuLevelSelectState()
		: base(EGameStateID.MenuLevelSelect)
	{
		OnLevelRequested = new AEvent<LevelData>();
		OnOptionsRequested = new AEvent();
		OnQuitRequested = new AEvent();
		m_ShouldHidePanel = true;
	}

	protected override void HandleEnter(AState prevState)
	{
		MenuUIManager ui = GolfManager.Instance.Menu.UI;
		if (ui != null)
		{
			m_Panel = ui.LevelSelectPanel;
			m_Binder.Bind(m_Panel.OnLevelRequested, HandleLevelRequested);
			m_Panel.Show();
			if (ui.OptionsPanel != null)
			{
				ui.OptionsPanel.Hide();
			}
			if (ui.AchievementsPanel != null)
			{
				ui.AchievementsPanel.Hide();
			}
			AUIMainMenuPanel currentPanel = ui.CurrentPanel;
			if (currentPanel != null)
			{
				currentPanel.SetOptionsButtonVisible();
			}
		}
		ReInput.ControllerHelper controllers = ReInput.controllers;
		if (controllers != null)
		{
			ActiveControllerChangedDelegate callback = HandleInputSourceChanged;
			controllers.AddLastActiveControllerChangedDelegate(callback);
			Controller lastActiveController = controllers.GetLastActiveController();
			HandleInputSourceChanged(lastActiveController);
		}
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		ReInput.ControllerHelper controllers = ReInput.controllers;
		if (controllers != null)
		{
			controllers.RemoveLastActiveControllerChangedDelegate(HandleInputSourceChanged);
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
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if (lastActiveControllerType != ControllerType.Custom)
		{
			Player rewiredPlayer = InputManager.GetRewiredPlayer();
			UpdateWorldInput(rewiredPlayer);
			UpdateOptionsInput(rewiredPlayer);
		}
		UpdateQuitInput();
	}

	private void UpdateWorldInput(Player player)
	{
		if (player != null && m_Panel != null)
		{
			if (player.GetButtonDown("act_LB"))
			{
				m_Panel.SelectPrevWorld(true);
			}
			else if (player.GetButtonDown("act_RB"))
			{
				m_Panel.SelectNextWorld(true);
			}
		}
		UpdateCarouselScrollWheel();
	}

	private void UpdateOptionsInput(Player player)
	{
		if (player == null)
		{
			return;
		}
		if (!player.GetButtonDown("act_Settings") && !player.GetButtonDown("key_1"))
		{
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnOptionsRequested.Invoke();
	}

	private void UpdateQuitInput()
	{
		Player player = InputManager.GetRewiredPlayer();
		if (Input.GetKeyDown(KeyCode.Escape) || (player != null && (player.GetButtonDown("act_Start") || player.GetButtonDown("key_4"))))
		{
			GolfManager.PlaySFX(ESFXType.ButtonClick);
			OnQuitRequested.Invoke();
		}
	}

	public void SetShouldHidePanel(bool set)
	{
		m_ShouldHidePanel = set;
	}

	private void UpdateCarouselScrollWheel()
	{
		if (m_Panel == null)
		{
			return;
		}
		float y = Input.mouseScrollDelta.y;
		if (Mathf.Abs(y) > 0.5f)
		{
			if (y < 0f)
			{
				m_Panel.SelectNextWorld(false);
			}
			else
			{
				m_Panel.SelectPrevWorld(false);
			}
		}
	}

	private void HandleLevelRequested(LevelData data)
	{
		OnLevelRequested.Invoke(data);
	}

	private void HandleInputSourceChanged(Controller controller)
	{
		if (controller == null)
		{
			return;
		}
		ControllerType type = controller.type;
		if (type != ControllerType.Joystick && controller.type != ControllerType.Keyboard)
		{
			if (m_Panel != null)
			{
				m_Panel.ClearNavigation();
			}
		}
		else if (m_Panel != null)
		{
			m_Panel.ResetNavigation();
		}
	}
}
