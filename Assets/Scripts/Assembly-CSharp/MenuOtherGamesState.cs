using LSTools;
using System;using Rewired;using UnityEngine;
public class MenuOtherGamesState : AGameState
{
	public readonly AEvent OnCloseRequested;

	private UIOtherGamesPanel m_Panel;

	public MenuOtherGamesState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleUpdate()
	{
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Panel.Hide();
		m_Binder.Unbind();
	}

	private void UpdateInput()
	{
	}

	private void HandleCloseRequested()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnCloseRequested.Invoke();
	}
}
