using System.Collections.Generic;
using LSTools;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
public class UILevelSelectPanel : AUIPanel
{
	public readonly AEvent<LevelData> OnLevelRequested;

	public UILevelSelectPanel()
	{
		OnLevelRequested = new AEvent<LevelData>();
		m_Panels = new Dictionary<WorldData, UILevelButtonsPanel>();
	}

	[SerializeField]
	private LevelSelectData m_Data;

	[SerializeField]
	[Space]
	protected UILevelCompletionCounter m_Counter;

	[SerializeField]
	private UIWorldButtonsPanel m_WorldSelectPanel;

	[SerializeField]
	private UICarousel m_WorldCarousel;

	[SerializeField]
	private UILevelButtonsPanel m_LevelButtonsPanelTemplate;

	private Dictionary<WorldData, UILevelButtonsPanel> m_Panels;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	public UILevelButton SelectedLevelButton { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (m_LevelButtonsPanelTemplate != null)
		{
			GameObject gameObject = m_LevelButtonsPanelTemplate.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_Counter != null)
		{
			m_Counter.Initialize();
		}
		if (m_WorldSelectPanel != null)
		{
			m_Binder.Bind(m_WorldSelectPanel.OnWorldRequested, HandleWorldRequested);
			m_Binder.Bind(m_WorldSelectPanel.OnPrevWorldRequested, HandlePrevWorldRequested);
			m_Binder.Bind(m_WorldSelectPanel.OnNextWorldRequested, HandleNextWorldRequested);
			m_WorldSelectPanel.Initialize();
			m_WorldSelectPanel.LoadWorlds(m_Data);
		}
		if (m_Data != null && m_Data.Worlds != null)
		{
			for (int i = 0; i < m_Data.Worlds.Count; i++)
			{
				SpawnLevelButtonsPanel(m_Data.Worlds[i]);
			}
			if (m_WorldSelectPanel != null && m_Data.Worlds.Count > 0)
			{
				m_WorldSelectPanel.RequestWorld(m_Data.Worlds[0], callback: true);
			}
			string lastPlayedLevel = (GolfManager.Instance != null && GolfManager.Instance.Save != null) ? GolfManager.Instance.Save.LastPlayedLevel : string.Empty;
			LevelData levelFromDisplayName = m_Data.GetLevelFromDisplayName(lastPlayedLevel);
			if (levelFromDisplayName != null && m_WorldSelectPanel != null && levelFromDisplayName.ParentWorld != null && m_Data.Worlds.Contains(levelFromDisplayName.ParentWorld))
			{
				m_WorldSelectPanel.RequestWorld(levelFromDisplayName.ParentWorld, callback: true);
				HandleLevelButtonSelected(GetLevelButton(levelFromDisplayName));
			}
		}
		if (m_WorldCarousel != null)
		{
			m_WorldCarousel.ForcePosition(m_WorldCarousel.TargetPosition);
			m_Binder.Bind(m_WorldCarousel.OnDragPositionUpdated, HandleDragPositionUpdated);
			m_Binder.Bind(m_WorldCarousel.OnDragFinished, HandleDragFinished);
		}
	}

	public override void Uninitialize()
	{
		if (m_WorldCarousel != null)
		{
			m_WorldCarousel.Uninitialize();
		}
		if (m_WorldSelectPanel != null)
		{
			m_WorldSelectPanel.Uninitialize();
		}
		if (m_Counter != null)
		{
			m_Counter.Uninitialize();
		}
		base.Uninitialize();
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		ResetNavigation();
	}

	public UILevelButton GetLevelButton(LevelData level)
	{
		foreach (KeyValuePair<WorldData, UILevelButtonsPanel> panel in m_Panels)
		{
			if (panel.Key.Levels.Contains(level))
			{
				UILevelButtonsPanel value = m_Panels[panel.Key];
				if (value != null)
				{
					return value.GetLevelButton(level);
				}
			}
		}
		return null;
	}

	private void SpawnLevelButtonsPanel(WorldData worldData)
	{
		if (worldData == null || m_LevelButtonsPanelTemplate == null)
		{
			return;
		}
		UILevelButtonsPanel uILevelButtonsPanel = UnityEngine.Object.Instantiate(m_LevelButtonsPanelTemplate);
		uILevelButtonsPanel.Initialize();
		uILevelButtonsPanel.LoadWorldLevels(m_Data, worldData);
		m_Binder.Bind(uILevelButtonsPanel.OnLevelRequested, HandleLevelRequested);
		m_Binder.Bind(uILevelButtonsPanel.OnLevelButtonSelected, HandleLevelButtonSelected);
		m_Binder.Bind(uILevelButtonsPanel.OnLevelButtonHovered, HandleLevelButtonHovered);
		if (m_WorldCarousel != null)
		{
			m_WorldCarousel.AddElement(uILevelButtonsPanel);
		}
		uILevelButtonsPanel.gameObject.SetActive(value: true);
		m_Panels.Add(worldData, uILevelButtonsPanel);
	}

	public void SelectNextWorld(bool resetSelection)
	{
		int selectedLevelButtonIndex = GetSelectedLevelButtonIndex();
		int num = SelectWorldOffset(1);
		if (m_Data != null && m_Data.Worlds != null && num >= 0 && num < m_Data.Worlds.Count)
		{
			WorldData worldData = m_Data.Worlds[num];
			if (worldData != null)
			{
				if (selectedLevelButtonIndex >= 0 && worldData.Levels != null)
				{
					int num2 = Mathf.FloorToInt((float)selectedLevelButtonIndex / 3f) * 3;
					if (num2 >= 0 && worldData.Levels.Count > num2)
					{
						HandleLevelButtonSelected(GetLevelButton(worldData.Levels[num2]));
					}
				}
				if (resetSelection)
				{
					ResetNavigation();
				}
			}
			GolfManager.PlaySFX(ESFXType.ButtonClick);
		}
		else
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
		}
	}

	public void SelectPrevWorld(bool resetSelection)
	{
		int selectedLevelButtonIndex = GetSelectedLevelButtonIndex();
		int num = SelectWorldOffset(-1);
		if (m_Data != null && m_Data.Worlds != null && num >= 0 && num < m_Data.Worlds.Count)
		{
			WorldData worldData = m_Data.Worlds[num];
			if (worldData != null)
			{
				if (selectedLevelButtonIndex >= 0 && worldData.Levels != null)
				{
					int num2 = Mathf.FloorToInt((float)selectedLevelButtonIndex / 3f) * 3 + 2;
					if (num2 >= 0 && worldData.Levels.Count > num2)
					{
						HandleLevelButtonSelected(GetLevelButton(worldData.Levels[num2]));
					}
				}
				if (resetSelection)
				{
					ResetNavigation();
				}
			}
			GolfManager.PlaySFX(ESFXType.ButtonClick);
		}
		else
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
		}
	}

	private int GetSelectedLevelButtonIndex()
	{
		if (SelectedLevelButton != null && SelectedLevelButton.Level != null && SelectedLevelButton.Level.ParentWorld != null)
		{
			return SelectedLevelButton.Level.ParentWorld.Levels.IndexOf(SelectedLevelButton.Level);
		}
		return -1;
	}

	public void ResetNavigation()
	{
		if (SelectedLevelButton != null && EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(SelectedLevelButton.gameObject);
		}
	}

	public void ClearNavigation()
	{
		if (EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
	}

	private int SelectWorldOffset(int offset)
	{
		if (m_WorldCarousel == null)
		{
			return -1;
		}
		return SelectWorldFromPos(m_WorldCarousel.Position + (float)offset, callback: true);
	}

	private int SelectWorldFromPos(float newPos, bool callback)
	{
		if (m_Data == null || m_Data.Worlds == null)
		{
			return -1;
		}
		int num = Mathf.RoundToInt(newPos);
		if (num >= 0 && num < m_Data.Worlds.Count)
		{
			WorldData worldData = m_Data.Worlds[num];
			if (worldData != null)
			{
				if (m_WorldSelectPanel != null)
				{
					m_WorldSelectPanel.RequestWorld(worldData, callback);
				}
				return num;
			}
		}
		return -1;
	}

	private void SelectLevelButton(LevelData level)
	{
		HandleLevelButtonSelected(GetLevelButton(level));
	}

	private void HandleLevelButtonSelected(UILevelButton button)
	{
		SelectedLevelButton = button;
		if (button == null || button.Level == null || m_Data == null || m_Data.Worlds == null)
		{
			return;
		}
		LevelData level = button.Level;
		if (level.ParentWorld != null)
		{
			int num = m_Data.Worlds.IndexOf(level.ParentWorld);
			if (num >= 0 && m_WorldCarousel != null && m_WorldCarousel.Position != (float)num)
			{
				SelectWorldFromPos(num, callback: false);
				m_WorldCarousel.SetTargetPosition(num);
			}
		}
	}

	private void HandleLevelButtonHovered(UILevelButton button)
	{
		SelectedLevelButton = button;
	}

	private void HandleDragPositionUpdated(float newPos)
	{
		SelectWorldFromPos(newPos, callback: false);
	}

	private void HandleDragFinished()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
	}

	private void HandleWorldRequested(WorldData worldData)
	{
		if (worldData == null || m_Data == null)
		{
			return;
		}
		int num = m_Data.Worlds.IndexOf(worldData);
		if (m_WorldCarousel != null)
		{
			m_WorldCarousel.SetTargetPosition(num);
		}
		ReInput.controllers.GetLastActiveControllerType();
		if (worldData.Levels != null && worldData.Levels.Count > 0)
		{
			HandleLevelButtonSelected(GetLevelButton(worldData.Levels[0]));
		}
	}

	private void HandlePrevWorldRequested()
	{
		SelectPrevWorld(resetSelection: false);
	}

	private void HandleNextWorldRequested()
	{
		SelectNextWorld(resetSelection: false);
	}

	private void HandleLevelRequested(LevelData data)
	{
		OnLevelRequested.Invoke(data);
	}
}
