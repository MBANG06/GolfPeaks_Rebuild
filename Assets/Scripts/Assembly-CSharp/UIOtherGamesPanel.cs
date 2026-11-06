using LSTools;
using UnityEngine;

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

	protected override bool m_InitializeVisible => false;

	public override void Initialize()
	{
	}

	protected override void HandleShow()
	{
	}

	private void HandleCloseButtonClicked()
	{
	}
}
