using LSTools;
using System;using Rewired;using UnityEngine;
public class MenuQuitConfirmState : AGameState
{
	public readonly AEvent OnYesRequested;

	public readonly AEvent OnNoRequested;

	private UIYesNoPanel m_Panel;

	private bool m_OneFrameInputWaitFinished;

	public MenuQuitConfirmState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		if (~(m_OneFrameInputWaitFinished ? 1u : 0u) == 0)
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
