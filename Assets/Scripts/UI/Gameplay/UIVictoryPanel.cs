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
		base.Initialize();
		InitializeButton(m_LevelSelectButton, HandleLevelSelectRequested);
		InitializeButton(m_NextWorldButton, HandleNextWorldRequested);
		InitializeButton(m_CreditsButton, HandleCreditsRequested);
		if (m_LevelButtonTemplate != null)
		{
			m_LevelButtonTemplate.gameObject.SetActive(value: false);
		}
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
		if (button == null)
		{
			return;
		}
		m_Binder.Bind(button.OnEnter, HandleButtonSelected);
		m_Binder.Bind(button.OnSelected, HandleButtonSelected);
		m_Binder.Bind(button.OnClicked, callback);
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		m_TitleGroup.alpha = 1f;
		m_PrimaryButtonGroup.alpha = 1f;
		if (!GolfManager.Instance.IsHorizontal)
		{
			m_SecondaryButtonGroup.alpha = 1f;
		}
		SetWorldPalette();
		GolfManager.PlaySFX(ESFXType.WorldComplete);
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
		if (m_NextWorldButton != null)
		{
			m_NextWorldButton.gameObject.SetActive(set);
		}
		if (m_CreditsButton != null)
		{
			m_CreditsButton.gameObject.SetActive(!set);
		}
		if (EventSystem.current == null)
		{
			return;
		}
		UIPaletteButton targetButton = set ? m_NextWorldButton : m_CreditsButton;
		if (targetButton != null)
		{
			EventSystem.current.SetSelectedGameObject(targetButton.gameObject);
		}
	}

	private void LoadLevelButtons(List<LevelData> data)
	{
		ClearLevelButtons();
		if (m_LevelButtonTemplate != null && data != null && data.Count >= 1)
		{
			for (int i = 0; i < data.Count; i++)
			{
				LevelData levelData = data[i];
				if (!(levelData != null))
				{
					continue;
				}
				Transform parent = (GolfManager.Instance.IsHorizontal ? m_PrimaryButtonGroup : m_SecondaryButtonGroup).transform;
				UIVictoryLevelButton uIVictoryLevelButton = UnityEngine.Object.Instantiate(m_LevelButtonTemplate, parent);
				if (!(uIVictoryLevelButton != null))
				{
					continue;
				}
				uIVictoryLevelButton.Initialize();
				uIVictoryLevelButton.SetLevel(levelData);
				m_LevelButtonBinder.Bind(uIVictoryLevelButton.OnEnter, HandleButtonSelected);
				m_LevelButtonBinder.Bind(uIVictoryLevelButton.OnSelected, HandleButtonSelected);
				m_LevelButtonBinder.Bind(uIVictoryLevelButton.OnLevelRequested, HandleLevelRequested);
				uIVictoryLevelButton.gameObject.SetActive(value: true);
				m_ActiveButtons.Add(levelData, uIVictoryLevelButton);
			}
		}
		if (m_NextWorldButton != null)
		{
			m_NextWorldButton.transform.SetAsLastSibling();
		}
		if (m_CreditsButton != null)
		{
			m_CreditsButton.transform.SetAsLastSibling();
		}
	}

	private void ClearLevelButtons()
	{
		foreach (UILevelButton value in m_ActiveButtons.Values)
		{
			UnityEngine.Object.Destroy(value.gameObject);
		}
		m_LevelButtonBinder.Unbind();
		m_ActiveButtons.Clear();
	}

	private void SetWorldPalette()
	{
		WorldPaletteData palette = GolfManager.Instance.Game.LevelMgr.CurrentLevel.Data.GetPalette();
		if (palette == null)
		{
			return;
		}
		if (m_TitleLabel != null)
		{
			m_TitleLabel.color = palette.LevelTextColor;
		}
		if (m_LevelSelectButton != null)
		{
			m_LevelSelectButton.SetPalette(palette);
		}
		if (m_CreditsButton != null)
		{
			m_CreditsButton.SetPalette(palette);
		}
		if (m_NextWorldButton != null)
		{
			WorldData nextWorld = GolfManager.Instance.Game.LevelMgr.GetNextWorld(GolfManager.Instance.Game.LevelMgr.CurrentLevel.Data.ParentWorld);
			if (nextWorld != null)
			{
				m_NextWorldButton.SetPalette(nextWorld.Palette);
			}
		}
		foreach (UIVictoryLevelButton value in m_ActiveButtons.Values)
		{
			value.SetPalette(palette);
		}
	}

	private void HandleButtonSelected(UIButton button)
	{
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleLevelSelectRequested()
	{
		OnLevelSelectRequested.Invoke();
	}

	private void HandleLevelRequested(LevelData data)
	{
		OnLevelRequested.Invoke(data);
	}

	private void HandleNextWorldRequested()
	{
		OnNextWorldRequested.Invoke();
	}

	private void HandleCreditsRequested()
	{
		OnCreditsRequested.Invoke();
	}

	public UIVictoryPanel()
	{
		OnLevelRequested = new AEvent<LevelData>();
		OnLevelSelectRequested = new AEvent();
		OnNextWorldRequested = new AEvent();
		OnCreditsRequested = new AEvent();
		m_ActiveButtons = new Dictionary<LevelData, UILevelButton>();
		m_LevelButtonBinder = new AEventBinder();
	}
}
