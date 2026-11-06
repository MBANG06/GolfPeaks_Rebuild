using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UITutorialWindow : AUIBehaviour
{
	[SerializeField]
	private ETutorialHideReason m_HideReason;

	[SerializeField]
	private List<AUIAnimWidget> m_AnimWidgets;

	public ETutorialHideReason HideReason => ETutorialHideReason.None;

	protected override void HandleShow()
	{
	}

	protected override void HandleHide()
	{
	}

	private void SetWidgetsVisibility(bool set)
	{
	}
}
