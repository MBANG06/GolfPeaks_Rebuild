using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;
using System;
public class AUIManager : AModule
{
	[SerializeField]
	private CanvasScaler m_Scaler;

	[SerializeField]
	private Vector2 m_HorizontalRatio;

	[SerializeField]
	private Vector2 m_Ratio4x3;

	[SerializeField]
	private Vector2 m_VerticalRatio;

	private List<AUIPanel> m_InitializedPanels;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleUninitialization()
	{
		ClearPanels();
	}

	protected void AddPanel(AUIPanel panel)
	{
	}

	protected void RemovePanel(AUIPanel panel, bool isClearing = false)
	{
		if (panel != null)
		{
			panel.Uninitialize();
			if (!isClearing)
			{
				bool flag = ((List<object>)(object)m_InitializedPanels).Remove((object)panel);
			}
		}
	}

	protected void ClearPanels()
	{
	}

	protected void UpdateScaling(bool isHorizontal)
	{
	}
}
