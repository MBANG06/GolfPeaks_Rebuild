using LSTools;
using UnityEngine;
using System;using UnityEngine.EventSystems;
public class UIYesNoPanel : AUIPanel
{
	public readonly AEvent OnYesRequested;

	public readonly AEvent OnNoRequested;

	[SerializeField]
	private UIGolfButton m_YesButton;

	[SerializeField]
	private UIGolfButton m_NoButton;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public override void Initialize()
	{
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			EventSystem current2 = EventSystem.current;
			current2.SetSelectedGameObject(null);
		}
	}

	private void HandleYesClicked()
	{
		OnYesRequested.Invoke();
	}

	private void HandleNoClicked()
	{
		OnNoRequested.Invoke();
	}
}
