using LSTools;
using UnityEngine;

public class UIYesNoPanel : AUIPanel
{
	public readonly AEvent OnYesRequested;

	public readonly AEvent OnNoRequested;

	[SerializeField]
	private UIGolfButton m_YesButton;

	[SerializeField]
	private UIGolfButton m_NoButton;

	protected override bool m_InitializeVisible => false;

	public override void Initialize()
	{
	}

	protected override void HandleShow()
	{
	}

	private void HandleYesClicked()
	{
	}

	private void HandleNoClicked()
	{
	}
}
