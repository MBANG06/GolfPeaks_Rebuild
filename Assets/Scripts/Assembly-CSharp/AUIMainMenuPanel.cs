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

	protected override bool m_InitializeVisible => false;

	public RectTransform MainPanelDir => null;

	public UIOtherGamesPanel OtherGamesPanel => null;

	protected override void Awake()
	{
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
	}

	public void SetOptionsButtonVisible()
	{
	}

	private void HandleButtonSelected(UIButton button)
	{
	}

	private void HandleOtherGamesClicked()
	{
	}

	private void HandleLevelSelectClicked()
	{
	}

	private void HandleOptionsClicked()
	{
	}

	private void HandleCreditsClicked()
	{
	}

	private void HandleLicenseProcessingFinished()
	{
	}
}
