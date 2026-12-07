using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UITutorialWindow : AUIBehaviour
{
	[SerializeField]
	private ETutorialHideReason m_HideReason;

	[SerializeField]
	private List<AUIAnimWidget> m_AnimWidgets = new List<AUIAnimWidget>();

	public ETutorialHideReason HideReason
	{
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
		for (int i = 0; i < m_AnimWidgets.Count; i++)
		{
			if (m_AnimWidgets[i] != null)
			{
				m_AnimWidgets[i].SetVisibility(set);
			}
		}
	}
}
