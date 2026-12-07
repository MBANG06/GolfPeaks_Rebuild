using LSTools;
using UnityEngine;
using UnityEngine.UI;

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
		SetVisible(false);
	}

	public void SetVisible(bool set)
	{
		m_MarkerRoot.gameObject.SetActive(set);
	}

	public void SetValid(bool set)
	{
		m_ValidGroup.gameObject.SetActive(set);
		m_InvalidGroup.gameObject.SetActive(!set);
	}

	public void SetRootPosition(Vector2 touchStart)
	{
		int width = Screen.width;
		int height = Screen.height;
		Vector2 sizeDelta = ((RectTransform)m_ParentCanvas.transform).sizeDelta;
		Vector3 localPosition = new Vector3((touchStart.x / (float)width - 0.5f) * sizeDelta.x, (touchStart.y / (float)height - 0.5f) * sizeDelta.y, 0f);
		m_MarkerRoot.localPosition = localPosition;
	}

	public void UpdateVisuals(Vector3 direction, bool isAboveThreshold)
	{
		m_ActiveImage.gameObject.SetActive(isAboveThreshold);
		if (isAboveThreshold)
		{
			EDirection dir = DirectionHelper.GetDirectionFromVector(direction);
			m_ActiveImage.transform.localRotation = Quaternion.Euler(0f, 0f, (int)dir * -90);
		}
	}
}
