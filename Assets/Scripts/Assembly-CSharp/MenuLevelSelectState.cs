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
		if (~(m_ShouldHidePanel ? 1u : 0u) == 0 && m_Panel != null)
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
	}

	private void UpdateOptionsInput(Player player)
	{
	}

	private void UpdateQuitInput()
	{
	}

	public void SetShouldHidePanel(bool set)
	{
		m_ShouldHidePanel = set;
	}

	private void UpdateCarouselScrollWheel()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)data);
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
