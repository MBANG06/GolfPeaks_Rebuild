using System;
using System.Collections.Generic;
using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
public class UIVictoryPanel : AUIPanel
{
	public readonly AEvent<LevelData> OnLevelRequested;

	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnNextWorldRequested;

	public readonly AEvent OnCreditsRequested;

	[SerializeField]
	private CanvasGroup m_TitleGroup;

	[SerializeField]
	private TMP_Text m_TitleLabel;

	[SerializeField]
	private UIVictoryLevelButton m_LevelButtonTemplate;

	[SerializeField]
	private CanvasGroup m_PrimaryButtonGroup;

	[SerializeField]
	private CanvasGroup m_SecondaryButtonGroup;

	[SerializeField]
	private UIPaletteButton m_LevelSelectButton;

	[SerializeField]
	private UIPaletteButton m_NextWorldButton;

	[SerializeField]
	private UIPaletteButton m_CreditsButton;

	private Dictionary<LevelData, UILevelButton> m_ActiveButtons;

	private readonly AEventBinder m_LevelButtonBinder;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public override void Initialize()
	{
	}

	public override void Uninitialize()
	{
		ResetElementVisibility();
		base.Uninitialize();
	}

	public void ResetElementVisibility()
	{
		m_TitleGroup.alpha = 0f;
		m_PrimaryButtonGroup.alpha = 0f;
		m_SecondaryButtonGroup.alpha = 0f;
		UpdateMainButtonVisibility(set: false);
		ClearLevelButtons();
	}

	private void InitializeButton(UIButton button, Action callback)
	{
	}

	protected override void HandleShow()
	{
	}

	public void EnableSecondaryButtonGroup(List<LevelData> data)
	{
		GameObject gameObject = m_SecondaryButtonGroup.gameObject;
		gameObject.SetActive(value: true);
		LoadLevelButtons(data);
	}

	public void DisableSecondaryButtonGroup()
	{
		GameObject gameObject = m_SecondaryButtonGroup.gameObject;
		gameObject.SetActive(value: false);
	}

	public void UpdateMainButtonVisibility(bool set)
	{
	}

	private void LoadLevelButtons(List<LevelData> data)
	{
	}

	private void ClearLevelButtons()
	{
	}

	private void SetWorldPalette()
	{
	}

	private void HandleButtonSelected(UIButton button)
	{
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX((ESFXType)touchCount);
		}
	}

	private void HandleLevelSelectRequested()
	{
		OnLevelSelectRequested.Invoke();
	}

	private void HandleLevelRequested(LevelData data)
	{
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)data);
	}

	private void HandleNextWorldRequested()
	{
		OnNextWorldRequested.Invoke();
	}

	private void HandleCreditsRequested()
	{
		OnCreditsRequested.Invoke();
	}
}
