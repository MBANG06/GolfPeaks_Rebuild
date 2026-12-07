using UnityEngine;

public class UIMainMenuVerticalPanel : AUIMainMenuPanel
{
	[SerializeField]
	private WatermarkCanvas m_WatermarkCanvas;

	protected override void InitializeButtons()
	{
		AddButtonSpacing();
		if (m_WatermarkCanvas != null)
		{
			m_WatermarkCanvas.PrepareVersionLabel();
		}
		base.InitializeButtons();
	}

	private void AddButtonSpacing()
	{
		GameObject gameObject = new GameObject("ButtonSpacing");
		gameObject.AddComponent(typeof(RectTransform));
		Transform transform = gameObject.transform;
		transform.SetParent(m_ButtonDir);
	}
}
