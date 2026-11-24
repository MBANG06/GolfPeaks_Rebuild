using LSTools;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIOtherGamesPanel : AUIPanel
{
	public readonly AEvent OnCloseRequested = new AEvent();

	[SerializeField]
	private UIGolfButton m_CloseButton;

	[SerializeField]
	private UIOtherGamesSection m_PupChampsSection;

	[SerializeField]
	private UIOtherGamesSection m_RailboundSection;

	[SerializeField]
	private UIOtherGamesSection m_InbentoSection;

	protected override bool m_InitializeVisible
	{
		get
		{
			return false;
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		m_Binder.Bind(m_CloseButton.OnClicked, HandleCloseButtonClicked);
		m_PupChampsSection.Initialize();
		m_RailboundSection.Initialize();
		m_InbentoSection.Initialize();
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
