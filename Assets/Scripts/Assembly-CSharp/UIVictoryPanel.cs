using System;
using System.Collections.Generic;
using LSTools;
using TMPro;
using UnityEngine;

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

	protected override bool m_InitializeVisible => false;

	public override void Initialize()
	{
	}

	public override void Uninitialize()
	{
	}

	public void ResetElementVisibility()
	{
	}

	private void InitializeButton(UIButton button, Action callback)
	{
	}

	protected override void HandleShow()
	{
	}

	public void EnableSecondaryButtonGroup(List<LevelData> data)
	{
	}

	public void DisableSecondaryButtonGroup()
	{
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
	}

	private void HandleLevelSelectRequested()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}

	private void HandleNextWorldRequested()
	{
	}

	private void HandleCreditsRequested()
	{
	}
}
