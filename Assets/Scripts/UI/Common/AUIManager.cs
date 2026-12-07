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
		UpdateScaling(GolfManager.Instance.IsHorizontal);
	}

	protected override void HandleUninitialization()
	{
		ClearPanels();
	}

	protected void AddPanel(AUIPanel panel)
	{
		if (panel != null)
		{
			panel.Initialize();
			m_InitializedPanels.Add(panel);
		}
	}

	protected void RemovePanel(AUIPanel panel, bool isClearing = false)
	{
		if (panel != null)
		{
			panel.Uninitialize();
			if (!isClearing)
			{
				m_InitializedPanels.Remove(panel);
			}
		}
	}

	protected void ClearPanels()
	{
		for (int num = m_InitializedPanels.Count - 1; num >= 0; num--)
		{
			RemovePanel(m_InitializedPanels[num], isClearing: true);
		}
		m_InitializedPanels.Clear();
	}

	protected void UpdateScaling(bool isHorizontal)
	{
		if (m_Scaler == null)
		{
			return;
		}
		Vector2 referenceResolution = (isHorizontal ? (PlatformManager.IsTablet ? m_Ratio4x3 : m_HorizontalRatio) : m_VerticalRatio);
		m_Scaler.referenceResolution = referenceResolution;
		m_Scaler.gameObject.SetActive(!m_Scaler.gameObject.activeSelf);
		m_Scaler.gameObject.SetActive(!m_Scaler.gameObject.activeSelf);
	}

	protected AUIManager()
	{
		m_HorizontalRatio = new Vector2(1920f, 1080f);
		m_Ratio4x3 = new Vector2(1550f, 1200f);
		m_VerticalRatio = new Vector2(1080f, 1920f);
		m_InitializedPanels = new List<AUIPanel>();
	}
}
