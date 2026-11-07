using System;
using LSTools;
using UnityEngine;

public class AUIMainMenuPanel : AUIPanel
{
	public readonly AEvent OnOtherGamesRequested;

	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnOptionsRequested;

	public readonly AEvent OnCreditsRequested;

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

	[NonSerialized]
	protected UIMainMenuButton m_OtherGamesButton;

	[NonSerialized]
	protected UIMainMenuButton m_LevelSelectButton;

	[NonSerialized]
	protected UIMainMenuButton m_OptionsButton;

	[NonSerialized]
	protected UIMainMenuButton m_CreditsButton;

	[SerializeField]
	[Space]
	private UIOtherGamesPanel m_OtherGamesPanel;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public RectTransform MainPanelDir 	{
		get
		{
			return m_MainPanelDir;
		}
	}

	public UIOtherGamesPanel OtherGamesPanel 	{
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
	}

	protected virtual void InitializeButtons()
	{
	}

	protected UIMainMenuSideButton InstantiateButton(UIMainMenuSideButtonData data, Action callback)
	{
		return null;
	}

	public void SetLevelSelectButtonVisible()
	{
		GameObject gameObject = m_LevelSelectButton.gameObject;
		gameObject.SetActive(value: true);
		m_OptionsButton.ResetAnimator();
		GameObject gameObject2 = m_OptionsButton.gameObject;
		gameObject2.SetActive(value: false);
	}

	public void SetOptionsButtonVisible()
	{
		GameObject gameObject = m_OptionsButton.gameObject;
		gameObject.SetActive(value: true);
		m_LevelSelectButton.ResetAnimator();
		GameObject gameObject2 = m_LevelSelectButton.gameObject;
		gameObject2.SetActive(value: false);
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

	private void HandleLicenseProcessingFinished()
	{
	}
}
