using System;
using System.Collections.Generic;
using LSTools;
using TMPro;
using UnityEngine;

public class UIMenuCreditsPanel : AUIPanel
{
	public readonly AEvent<LevelData> OnLevelRequested;

	[SerializeField]
	private CreditsData m_CreditsData;

	[SerializeField]
	private bool m_Autoscroll;

	[SerializeField]
	private RectTransform m_CreditsDir;

	[SerializeField]
	private LocalizedTMP_Text m_SectionNameTemplate;

	[SerializeField]
	private TMP_Text m_BlockTemplate;

	[SerializeField]
	[Header("Special Level")]
	private LevelData m_SpecialLevelData;

	[SerializeField]
	private RectTransform m_LevelButtonContainer;

	[SerializeField]
	private UILevelButton m_LevelButtonTemplate;

	[SerializeField]
	protected AudioSource m_LevelButtonClickSFX;

	[SerializeField]
	private float m_SelectSpecialLevelPositionThreshold;

	[NonSerialized]
	private List<GameObject> m_CreditsObjects;

	[NonSerialized]
	private string m_PrevLanguage;

	private GameObject m_SpecialLevelButton;

	private const float DEFAULT_SCROLL_SPEED = 50f;

	private const float MAX_SCROLL_SPEED = 1500f;

	private float m_scrollSpeed;

	protected override bool m_InitializeVisible => false;

	public override void Initialize()
	{
	}

	protected override void Update()
	{
	}

	protected override void HandleShow()
	{
	}

	private void PrepareCredits()
	{
	}

	private void InstantiateSectionName(string key)
	{
	}

	private void InstantiateBlock(string text)
	{
	}

	private void InstantiateSection(ACreditsSection section)
	{
	}

	private void InstantiateSpecialLevelButton()
	{
	}

	private void ClearCredits()
	{
	}

	public void UpdateScrollSpeed(float factor)
	{
	}

	private void UpdateScroll()
	{
	}

	private void HandleLevelButtonSelected(UIButton button)
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}

	public void ResizeAfterReparenting()
	{
	}

	public void HandleScrollValueChanged(Vector2 position)
	{
	}
}
