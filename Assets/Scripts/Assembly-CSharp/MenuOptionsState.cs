using LSTools;
using Rewired;
using System;using UnityEngine;
public class MenuOptionsState : AGameState
{
	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnOtherGamesRequested;

	public readonly AEvent OnQuitRequested;

	private UIMenuOptionsPanel m_Panel;

	private MenuClearSaveState m_ClearSaveState;

	private bool m_ShouldHidePanel;

	public MenuOptionsState()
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
			UpdateLevelSelectInput(rewiredPlayer);
		}
		UpdateScroll();
	}

	private void UpdateScroll()
	{
	}

	private void UpdateLevelSelectInput(Player player)
	{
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
	}

	protected void HandleClearSaveYesRequested()
	{
	}

	protected void HandleClearSaveNoRequested()
	{
		FSM.Reset();
		m_Panel.ResetSelectionToClearSave();
	}
}
