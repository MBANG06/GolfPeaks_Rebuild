using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System;
public class UITutorialWindow : AUIBehaviour
{
	[SerializeField]
	private ETutorialHideReason m_HideReason;

	[SerializeField]
	private List<AUIAnimWidget> m_AnimWidgets;

	public ETutorialHideReason HideReason 	{
		get
		{
			return m_HideReason;
		}
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		SetWidgetsVisibility(set: true);
	}

	protected override void HandleHide()
	{
		SetWidgetsVisibility(set: false);
		base.HandleHide();
	}

	private void SetWidgetsVisibility(bool set)
	{
	}
}
