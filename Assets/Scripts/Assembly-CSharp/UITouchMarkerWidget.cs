using LSTools;
using UnityEngine;
using UnityEngine.UI;
using System;
public class UITouchMarkerWidget : AUIBehaviour
{
	[SerializeField]
	[Space]
	private Canvas m_ParentCanvas;

	[SerializeField]
	private RectTransform m_MarkerRoot;

	[SerializeField]
	private Image m_BaseImage;

	[SerializeField]
	private Image m_ActiveImage;

	[SerializeField]
	private Image m_InvalidImage;

	[SerializeField]
	private CanvasGroup m_ValidGroup;

	[SerializeField]
	private CanvasGroup m_InvalidGroup;

	public override void Initialize()
	{
		base.Initialize();
		SetVisible(set: false);
	}

	public void SetVisible(bool set)
	{
		GameObject gameObject = m_MarkerRoot.gameObject;
		gameObject.SetActive(set);
	}

	public void SetValid(bool set)
	{
	}

	public void SetRootPosition(Vector2 touchStart)
	{
	}

	public void UpdateVisuals(Vector3 direction, bool isAboveThreshold)
	{
	}
}
