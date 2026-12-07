using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UILevelButtonsPanel : AUICarouselElement
{
	public readonly AEvent<UILevelButton> OnLevelButtonSelected = new AEvent<UILevelButton>();

	public readonly AEvent<UILevelButton> OnLevelButtonHovered = new AEvent<UILevelButton>();

	public readonly AEvent<LevelData> OnLevelRequested = new AEvent<LevelData>();

	[SerializeField]
	private UILevelButton m_ButtonTemplate;

	[SerializeField]
	private RectTransform m_ButtonDir;

	private Dictionary<LevelData, UILevelButton> m_ActiveButtons;

	private readonly AEventBinder m_Binder;

	public UILevelButtonsPanel()
	{
		m_ActiveButtons = new Dictionary<LevelData, UILevelButton>();
		m_Binder = new AEventBinder();
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_ButtonTemplate != null)
		{
			m_ButtonTemplate.gameObject.SetActive(value: false);
		}
	}

	public void LoadWorldLevels(LevelSelectData selectData, WorldData worldData)
	{
		ClearList();
		if (worldData == null || m_ButtonTemplate == null)
		{
			return;
		}
		List<LevelData> levels = worldData.Levels;
		for (int i = 0; i < levels.Count; i++)
		{
			LevelData level = levels[i];
			if (level == null)
			{
				continue;
			}
			UILevelButton button = UnityEngine.Object.Instantiate(m_ButtonTemplate, m_ButtonDir);
			button.Initialize();
			button.SetLevel(level);
			m_Binder.Bind(button.OnSelected, HandleLevelButtonSelected);
			m_Binder.Bind(button.OnEnter, HandleLevelButtonHovered);
			m_Binder.Bind(button.OnLevelRequested, HandleLevelRequested);
			button.gameObject.SetActive(value: true);
			m_ActiveButtons.Add(level, button);
		}
	}

	public UILevelButton GetLevelButton(LevelData level)
	{
		if (m_ActiveButtons.ContainsKey(level))
		{
			return m_ActiveButtons[level];
		}
		return null;
	}

	private void ClearList()
	{
		foreach (UILevelButton value in m_ActiveButtons.Values)
		{
			UnityEngine.Object.Destroy(value.gameObject);
		}
		m_ActiveButtons.Clear();
	}

	private void HandleLevelButtonSelected(UIButton button)
	{
		UILevelButton uILevelButton = button as UILevelButton;
		if (uILevelButton != null)
		{
			int touchCount = InputManager.GetTouchCount();
			if (touchCount == 0)
			{
				GolfManager.PlaySFX(ESFXType.LevelButtonSelect);
			}
			OnLevelButtonSelected.Invoke(uILevelButton);
		}
	}

	private void HandleLevelButtonHovered(UIButton button)
	{
		UILevelButton uILevelButton = button as UILevelButton;
		if (uILevelButton != null)
		{
			int touchCount = InputManager.GetTouchCount();
			if (touchCount == 0)
			{
				GolfManager.PlaySFX(ESFXType.LevelButtonSelect);
			}
			OnLevelButtonHovered.Invoke(uILevelButton);
		}
	}

	private void HandleLevelRequested(LevelData data)
	{
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		OnLevelRequested.Invoke(data);
	}
}
