using LSTools;
using UnityEngine;

public class UIMainMenuHorizontalPanel : AUIMainMenuPanel
{
	public readonly AEvent OnQuitRequested = new AEvent();

	[SerializeField]
	private UIMainMenuSideButtonData m_QuitData;

	[SerializeField]
	private WatermarkCanvas m_WatermarkCanvas;

	protected override void InitializeButtons()
	{
		base.InitializeButtons();
		if (!PlatformManager.IsTablet)
		{
			InstantiateButton(m_QuitData, HandleQuitClicked);
		}
		if (m_WatermarkCanvas != null)
		{
			m_WatermarkCanvas.PrepareVersionLabel();
		}
	}

	private void HandleQuitClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnQuitRequested.Invoke();
	}
}
