using System;
using System.Collections.Generic;
using LSTools;
using TMPro;
using UnityEngine;
using System.Runtime.CompilerServices;using Rewired;using UnityEngine.EventSystems;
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

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_SectionNameTemplate != null)
		{
			GameObject gameObject = m_SectionNameTemplate.gameObject;
			gameObject.SetActive(value: false);
		}
		if (m_BlockTemplate != null)
		{
			GameObject gameObject2 = m_BlockTemplate.gameObject;
			gameObject2.SetActive(value: false);
		}
		if (m_LevelButtonContainer != null)
		{
			GameObject gameObject3 = m_LevelButtonContainer.gameObject;
			gameObject3.SetActive(value: false);
		}
		if (m_LevelButtonTemplate != null)
		{
			GameObject gameObject4 = m_LevelButtonTemplate.gameObject;
			gameObject4.SetActive(value: false);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (~(m_Autoscroll ? 1u : 0u) == 0)
		{
			UpdateScroll();
		}
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		PrepareCredits();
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
		if (section != null)
		{
			InstantiateSectionName(section.SectionKey);
			string credits = section.GetCredits();
			InstantiateBlock(credits);
		}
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
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX((ESFXType)touchCount);
		}
	}

	private void HandleLevelRequested(LevelData data)
	{
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)data);
	}

	public void ResizeAfterReparenting()
	{
	}

	public void HandleScrollValueChanged(Vector2 position)
	{
	}
}
