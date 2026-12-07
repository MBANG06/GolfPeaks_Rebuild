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

	private const float MAX_SCROLL_SPEED = 1450f;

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
		if (m_Autoscroll)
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
		if (m_CreditsData == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(m_PrevLanguage) && m_PrevLanguage == LocalizationManager.Language)
		{
			return;
		}
		ClearCredits();
		if (m_CreditsData.UseCustomCredits)
		{
			if (m_CreditsData.CustomSections != null)
			{
				for (int i = 0; i < m_CreditsData.CustomSections.Count; i++)
				{
					CustomCreditsSection customSection = m_CreditsData.CustomSections[i];
					if (customSection == null)
					{
						continue;
					}
					if (!string.IsNullOrEmpty(customSection.SectionTitle))
					{
						InstantiateSectionName(customSection.SectionTitle, customSection.TitleIsLocalizationKey);
					}
					if (!string.IsNullOrEmpty(customSection.Content))
					{
						InstantiateBlock(customSection.Content);
					}
				}
			}
			if (!string.IsNullOrEmpty(m_CreditsData.CustomFooterText))
			{
				InstantiateBlock("\n");
				InstantiateSectionName(m_CreditsData.CustomFooterText, m_CreditsData.CustomFooterIsLocalizationKey);
				InstantiateBlock("\n");
			}
			if (m_CreditsData.ShowSpecialLevelButton)
			{
				InstantiateSpecialLevelButton();
				InstantiateBlock("\n");
			}
			m_PrevLanguage = LocalizationManager.Language;
			return;
		}
		if (m_CreditsData.Developers != null)
		{
			InstantiateBlock(m_CreditsData.Developers.GetCredits());
		}
		InstantiateSection(m_CreditsData.Music);
		InstantiateSection(m_CreditsData.Sound);
		InstantiateSection(m_CreditsData.Tools);
		InstantiateSection(m_CreditsData.AdditionalProduction);
		InstantiateSection(m_CreditsData.AdditionalArt);
		InstantiateSection(m_CreditsData.PromoArt);
		InstantiateSection(m_CreditsData.Localization);
		InstantiateSection(m_CreditsData.Testers);
		InstantiateSection(m_CreditsData.Special);
		InstantiateSection(m_CreditsData.Cats);
		InstantiateSection(m_CreditsData.Assets);
		if (m_CreditsData.AndYou != null && !string.IsNullOrEmpty(m_CreditsData.AndYou.Name))
		{
			InstantiateBlock("\n");
			InstantiateSectionName(m_CreditsData.AndYou.Name, isKey: true);
			InstantiateBlock("\n");
		}
		if (m_CreditsData.ShowSpecialLevelButton)
		{
			InstantiateSpecialLevelButton();
			InstantiateBlock("\n");
		}
		m_PrevLanguage = LocalizationManager.Language;
	}

	private void InstantiateSectionName(string text, bool isKey = true)
	{
		if (m_SectionNameTemplate == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		LocalizedTMP_Text localizedTMP_Text = Instantiate(m_SectionNameTemplate, m_CreditsDir);
		localizedTMP_Text.SetText(text, isKey);
		localizedTMP_Text.gameObject.SetActive(value: true);
		m_CreditsObjects.Add(localizedTMP_Text.gameObject);
	}

	private void InstantiateBlock(string text)
	{
		if (m_BlockTemplate == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		TMP_Text tMP_Text = Instantiate(m_BlockTemplate, m_CreditsDir);
		tMP_Text.text = text;
		tMP_Text.gameObject.SetActive(value: true);
		m_CreditsObjects.Add(tMP_Text.gameObject);
	}

	private void InstantiateSection(ACreditsSection section)
	{
		if (section != null)
		{
			string credits = section.GetCredits();
			if (!string.IsNullOrWhiteSpace(credits))
			{
				InstantiateSectionName(section.SectionKey, isKey: true);
				InstantiateBlock(credits);
			}
		}
	}

	private void InstantiateSpecialLevelButton()
	{
		if (m_LevelButtonContainer == null || m_LevelButtonTemplate == null || m_SpecialLevelData == null)
		{
			return;
		}
		RectTransform rectTransform = Instantiate(m_LevelButtonContainer, m_CreditsDir);
		rectTransform.gameObject.SetActive(value: true);
		m_CreditsObjects.Add(rectTransform.gameObject);
		UILevelButton uILevelButton = Instantiate(m_LevelButtonTemplate, rectTransform);
		uILevelButton.Initialize();
		uILevelButton.SetLevel(m_SpecialLevelData);
		m_Binder.Bind(uILevelButton.OnEnter, HandleLevelButtonSelected);
		m_Binder.Bind(uILevelButton.OnSelected, HandleLevelButtonSelected);
		m_Binder.Bind(uILevelButton.OnLevelRequested, HandleLevelRequested);
		uILevelButton.gameObject.SetActive(value: true);
		RectTransform rectTransform2 = uILevelButton.RectTransform;
		rectTransform2.sizeDelta = new Vector2(300f, rectTransform2.sizeDelta.y);
		m_SpecialLevelButton = uILevelButton.gameObject;
	}

	private void ClearCredits()
	{
		m_Binder.Unbind();
		for (int i = 0; i < m_CreditsObjects.Count; i++)
		{
			GameObject gameObject = m_CreditsObjects[i];
			if (gameObject != null)
			{
				Destroy(gameObject);
			}
		}
		m_CreditsObjects.Clear();
		m_SpecialLevelButton = null;
	}

	public void UpdateScrollSpeed(float factor)
	{
		float num = Mathf.Min(Mathf.Abs(factor), 1f) * MAX_SCROLL_SPEED + DEFAULT_SCROLL_SPEED;
		m_scrollSpeed = ((factor >= 0f) ? num : (0f - num));
	}

	private void UpdateScroll()
	{
		if (m_CreditsDir == null)
		{
			return;
		}
		Transform transform = m_CreditsDir.transform;
		Vector3 localPosition = transform.localPosition;
		transform.localPosition = new Vector3(localPosition.x, localPosition.y + Time.deltaTime * m_scrollSpeed, localPosition.z);
	}

	private void HandleLevelButtonSelected(UIButton button)
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleLevelRequested(LevelData data)
	{
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		OnLevelRequested.Invoke(data);
	}

	public void ResizeAfterReparenting()
	{
		Transform transform = Transform;
		if (transform != null)
		{
			transform.localPosition = Vector3.zero;
			((RectTransform)transform).sizeDelta = Vector2.zero;
			transform.localScale = Vector3.one;
		}
	}

	public void HandleScrollValueChanged(Vector2 position)
	{
		if (EventSystem.current == null)
		{
			return;
		}
		if (position.y > m_SelectSpecialLevelPositionThreshold)
		{
			if (EventSystem.current.currentSelectedGameObject == m_SpecialLevelButton)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
		else if (EventSystem.current.currentSelectedGameObject != m_SpecialLevelButton)
		{
			EventSystem.current.SetSelectedGameObject(m_SpecialLevelButton);
		}
	}

	public UIMenuCreditsPanel()
	{
		OnLevelRequested = new AEvent<LevelData>();
		m_CreditsObjects = new List<GameObject>();
		m_scrollSpeed = DEFAULT_SCROLL_SPEED;
		m_PrevLanguage = string.Empty;
	}
}
