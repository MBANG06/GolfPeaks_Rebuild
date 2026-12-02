using System;
using LSTools;
using UnityEngine;

public class AUIMainMenuPanel : AUIPanel
{
	public readonly AEvent OnOtherGamesRequested = new AEvent();

	public readonly AEvent OnLevelSelectRequested = new AEvent();

	public readonly AEvent OnOptionsRequested = new AEvent();

	public readonly AEvent OnCreditsRequested = new AEvent();

	public readonly AEvent OnAchievementMenuRequested = new AEvent();

	[SerializeField]
	protected RectTransform m_MainPanelDir;

	[SerializeField]
	[Header("Buttons")]
	protected UIMainMenuSideButton m_ButtonTemplate;

	[SerializeField]
	protected RectTransform m_ButtonDir;

	[Space]
	[SerializeField]
	private UIMainMenuSideButtonData m_OtherGamesData;

	[SerializeField]
	private UIMainMenuSideButtonData m_LevelSelectData;

	[SerializeField]
	private UIMainMenuSideButtonData m_OptionsData;

	[SerializeField]
	private UIMainMenuSideButtonData m_CreditsData;

	[SerializeField]
	protected UIMainMenuSideButtonData m_AchievementMenuData;

	[NonSerialized]
	protected UIMainMenuButton m_OtherGamesButton;

	[NonSerialized]
	protected UIMainMenuButton m_LevelSelectButton;

	[NonSerialized]
	protected UIMainMenuButton m_OptionsButton;

	[NonSerialized]
	protected UIMainMenuButton m_CreditsButton;

	[NonSerialized]
	protected UIMainMenuSideButton m_AchievementButton;

	[SerializeField]
	[Space]
	private UIOtherGamesPanel m_OtherGamesPanel;

	protected override bool m_InitializeVisible
	{
		get
		{
			return false;
		}
	}

	public RectTransform MainPanelDir
	{
		get
		{
			return m_MainPanelDir;
		}
	}

	public UIOtherGamesPanel OtherGamesPanel
	{
		get
		{
			return m_OtherGamesPanel;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		GameObject gameObject = m_ButtonTemplate.gameObject;
		gameObject.SetActive(value: false);
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_ButtonTemplate != null)
		{
			m_ButtonTemplate.gameObject.SetActive(value: false);
		}
		InitializeButtons();
		m_OtherGamesPanel.Hide();
		if (GolfManager.Instance.Achievements != null)
		{
			m_Binder.Bind(GolfManager.Instance.Achievements.OnAchievementsUpdated, RefreshAchievementBadge);
		}
		RefreshAchievementBadge();
		if (GolfManager.Instance.License.IsProcessingFinished)
		{
			HandleLicenseProcessingFinished();
		}
		else
		{
			m_Binder.Bind(GolfManager.Instance.License.OnProcessingFinished, HandleLicenseProcessingFinished);
		}
	}

	protected virtual void InitializeButtons()
	{
		m_OtherGamesButton = InstantiateButton(m_OtherGamesData, HandleOtherGamesClicked);
		m_LevelSelectButton = InstantiateButton(m_LevelSelectData, HandleLevelSelectClicked);
		m_OptionsButton = InstantiateButton(m_OptionsData, HandleOptionsClicked);
		m_AchievementButton = InstantiateButton(m_AchievementMenuData, HandleAchievementMenuClicked);
		m_CreditsButton = InstantiateButton(m_CreditsData, HandleCreditsClicked);
		GameObject gameObject = m_OtherGamesButton.gameObject;
		gameObject.SetActive(value: false);
		if (m_AchievementButton != null)
		{
			m_AchievementButton.SetInteractable(set: true);
		}
	}

	protected UIMainMenuSideButton InstantiateButton(UIMainMenuSideButtonData data, Action callback)
	{
		UIMainMenuSideButton uIMainMenuSideButton = UnityEngine.Object.Instantiate(m_ButtonTemplate, m_ButtonDir);
		uIMainMenuSideButton.SetData(data);
		m_Binder.Bind(uIMainMenuSideButton.OnEnter, new Action<UIButton>(HandleButtonSelected));
		m_Binder.Bind(uIMainMenuSideButton.OnSelected, new Action<UIButton>(HandleButtonSelected));
		m_Binder.Bind(uIMainMenuSideButton.OnClicked, callback);
		GameObject gameObject = uIMainMenuSideButton.gameObject;
		gameObject.SetActive(value: true);
		return uIMainMenuSideButton;
	}

	public virtual void SetLevelSelectButtonVisible()
	{
		if (m_OptionsButton != null)
		{
			m_OptionsButton.ResetAnimator();
			m_OptionsButton.gameObject.SetActive(value: false);
		}
		if (m_AchievementButton != null)
		{
			m_AchievementButton.SetHighlight(set: false);
			m_AchievementButton.gameObject.SetActive(value: true);
		}
		if (m_LevelSelectButton != null && m_OptionsButton != null)
		{
			m_LevelSelectButton.Transform.SetSiblingIndex(m_OptionsButton.Transform.GetSiblingIndex());
			m_LevelSelectButton.ResetAnimator();
			m_LevelSelectButton.gameObject.SetActive(value: true);
		}
	}

	public virtual void SetOptionsButtonVisible()
	{
		if (m_LevelSelectButton != null)
		{
			m_LevelSelectButton.ResetAnimator();
			m_LevelSelectButton.gameObject.SetActive(value: false);
		}
		if (m_OptionsButton != null)
		{
			m_OptionsButton.gameObject.SetActive(value: true);
		}
		if (m_AchievementButton != null)
		{
			m_AchievementButton.SetHighlight(set: false);
			m_AchievementButton.gameObject.SetActive(value: true);
		}
	}

	public virtual void SetAchievementsActiveState()
	{
		if (m_AchievementButton != null)
		{
			m_AchievementButton.SetHighlight(set: false);
			m_AchievementButton.ResetAnimator();
			m_AchievementButton.gameObject.SetActive(value: false);
		}
		if (m_OptionsButton != null)
		{
			m_OptionsButton.gameObject.SetActive(value: true);
		}
		if (m_LevelSelectButton != null && m_AchievementButton != null)
		{
			m_LevelSelectButton.Transform.SetSiblingIndex(m_AchievementButton.Transform.GetSiblingIndex());
			m_LevelSelectButton.ResetAnimator();
			m_LevelSelectButton.gameObject.SetActive(value: true);
		}
	}

	public void RefreshAchievementBadge()
	{
		if (m_AchievementButton == null || GolfManager.Instance == null || GolfManager.Instance.Achievements == null)
		{
			return;
		}
		m_AchievementButton.SetBadgeCount(GolfManager.Instance.Achievements.GetUnclaimedCount());
	}

	private void HandleButtonSelected(UIButton button)
	{
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX((ESFXType)touchCount);
		}
	}

	private void HandleOtherGamesClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnOtherGamesRequested.Invoke();
	}

	private void HandleLevelSelectClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnLevelSelectRequested.Invoke();
	}

	private void HandleOptionsClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnOptionsRequested.Invoke();
	}

	private void HandleCreditsClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnCreditsRequested.Invoke();
	}

	protected void HandleAchievementMenuClicked()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnAchievementMenuRequested.Invoke();
	}

	private void HandleLicenseProcessingFinished()
	{
		m_Binder.Unbind(GolfManager.Instance.License.OnProcessingFinished, HandleLicenseProcessingFinished);
	}
}
