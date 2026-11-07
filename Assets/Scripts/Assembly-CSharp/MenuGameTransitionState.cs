using LSTools;
using UnityEngine;
using System;
public class MenuGameTransitionState : AGameState
{
	public readonly AEvent OnFinished;

	private UITransitionPanel m_Panel;

	private bool m_IsShowing;

	private static readonly Color FALLBACK_COLOR;

	public MenuGameTransitionState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	public void SetShow(bool set)
	{
		m_IsShowing = set;
	}

	public void SetPanelColor(Color col)
	{
	}

	private void HandleTransitionFinished()
	{
		OnFinished.Invoke();
	}
}
