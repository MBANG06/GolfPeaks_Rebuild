using LSTools;
using UnityEngine;
using System;using UnityEngine.SocialPlatforms;
public class UIMainMenuHorizontalPanel : AUIMainMenuPanel
{
	public readonly AEvent OnAchievementMenuRequested;

	public readonly AEvent OnQuitRequested;

	[SerializeField]
	private UIMainMenuSideButtonData m_AchievementMenuData;

	[SerializeField]
	private UIMainMenuSideButtonData m_QuitData;

	private UIMainMenuButton m_AchievementButton;

	[SerializeField]
	private WatermarkCanvas m_WatermarkCanvas;

	protected override void InitializeButtons()
	{
	}

	private void HandleAchievementMenuClicked()
	{
		OnAchievementMenuRequested.Invoke();
	}

	private void HandleQuitClicked()
	{
		OnQuitRequested.Invoke();
	}
}
