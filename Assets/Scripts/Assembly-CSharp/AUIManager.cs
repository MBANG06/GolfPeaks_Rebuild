using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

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
	}

	protected void AddPanel(AUIPanel panel)
	{
	}

	protected void RemovePanel(AUIPanel panel, bool isClearing = false)
	{
	}

	protected void ClearPanels()
	{
	}

	protected void UpdateScaling(bool isHorizontal)
	{
	}
}
