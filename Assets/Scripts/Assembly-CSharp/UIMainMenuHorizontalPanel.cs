using LSTools;
using UnityEngine;
using System;
using UnityEngine.SocialPlatforms;

public class UIMainMenuHorizontalPanel : AUIMainMenuPanel
{
	public readonly AEvent OnAchievementMenuRequested = new AEvent();

	public readonly AEvent OnQuitRequested = new AEvent();

	[SerializeField]
	private UIMainMenuSideButtonData m_AchievementMenuData;

	[SerializeField]
	private UIMainMenuSideButtonData m_QuitData;

	private UIMainMenuButton m_AchievementButton;

	[SerializeField]
	private WatermarkCanvas m_WatermarkCanvas;

	protected override void InitializeButtons()
	{
		base.InitializeButtons();
		m_AchievementButton = InstantiateButton(m_AchievementMenuData, HandleAchievementMenuClicked);
		if (!Social.Active.localUser.authenticated)
		{
			m_AchievementButton.SetInteractable(set: false);
			Social.localUser.Authenticate(HandleAuthenticated);
		}
		if (!PlatformManager.IsTablet)
		{
			InstantiateButton(m_QuitData, HandleQuitClicked);
		}
		if (m_WatermarkCanvas != null)
		{
			m_WatermarkCanvas.PrepareVersionLabel();
		}
	}

	private void HandleAuthenticated(bool success, string message)
	{
		if (!success)
		{
			return;
		}
		m_AchievementButton.SetInteractable(set: true);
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
