using LSTools;
using UnityEngine;
using System;using UnityEngine.EventSystems;
public class UIOtherGamesPanel : AUIPanel
{
	public readonly AEvent OnCloseRequested;

	[SerializeField]
	private UIGolfButton m_CloseButton;

	[SerializeField]
	private UIOtherGamesSection m_PupChampsSection;

	[SerializeField]
	private UIOtherGamesSection m_RailboundSection;

	[SerializeField]
	private UIOtherGamesSection m_InbentoSection;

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

	private void HandleCloseButtonClicked()
	{
		OnCloseRequested.Invoke();
	}
}
