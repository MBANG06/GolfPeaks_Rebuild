using System.Collections.Generic;
using LSTools;
using UnityEngine;
using System;using Rewired;using UnityEngine.EventSystems;
public class UILevelSelectPanel : AUIPanel
{
	public readonly AEvent<LevelData> OnLevelRequested;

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
		GameObject gameObject = m_LevelButtonsPanelTemplate.gameObject;
		gameObject.SetActive(value: false);
	}

	public override void Initialize()
	{
	}

	public override void Uninitialize()
	{
		m_WorldCarousel.Uninitialize();
		m_WorldSelectPanel.Uninitialize();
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
		return null;
	}

	private void SpawnLevelButtonsPanel(WorldData worldData)
	{
	}

	public void SelectNextWorld(bool resetSelection)
	{
	}

	public void SelectPrevWorld(bool resetSelection)
	{
	}

	private int GetSelectedLevelButtonIndex()
	{
		return 0;
	}

	public void ResetNavigation()
	{
		if (SelectedLevelButton != null)
		{
			EventSystem current = EventSystem.current;
			if (current != null)
			{
				EventSystem current2 = EventSystem.current;
				GameObject selectedGameObject = SelectedLevelButton.gameObject;
				current2.SetSelectedGameObject(selectedGameObject);
			}
		}
	}

	public void ClearNavigation()
	{
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			EventSystem current2 = EventSystem.current;
			current2.SetSelectedGameObject(null);
		}
	}

	private int SelectWorldOffset(int offset)
	{
		return 0;
	}

	private int SelectWorldFromPos(float newPos, bool callback)
	{
		return 0;
	}

	private void SelectLevelButton(LevelData level)
	{
		UILevelButton levelButton = GetLevelButton(level);
		HandleLevelButtonSelected(levelButton);
	}

	private void HandleLevelButtonSelected(UILevelButton button)
	{
		//IL_0089: Expected I4, but got I8
		//IL_00a3: Expected Obj, but got I4
		//IL_00cd: Invalid comparison between F4 and I4
		//IL_00f0: Expected F4, but got I4
		//IL_0108: Expected F4, but got I4
		SelectedLevelButton = button;
		LevelData levelData = button.Level;
		if (!(levelData.ParentWorld != null))
		{
			return;
		}
		LevelSelectData data = m_Data;
		int num = ((List<object>)(object)data.Worlds).IndexOf((object)levelData.ParentWorld);
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		if (obj == null)
		{
			UICarousel worldCarousel = m_WorldCarousel;
			if (worldCarousel.Position != (float)num)
			{
				int num3 = SelectWorldFromPos(num, callback: false);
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
		int num = SelectWorldFromPos(newPos, callback: false);
	}

	private void HandleDragFinished()
	{
	}

	private void HandleWorldRequested(WorldData worldData)
	{
		//IL_0030: Expected F4, but got I4
		LevelSelectData data = m_Data;
		int num = ((List<object>)(object)data.Worlds).IndexOf((object)worldData);
		m_WorldCarousel.SetTargetPosition(num);
		ReInput.ControllerHelper controllers = ReInput.controllers;
		ControllerType lastActiveControllerType = controllers.GetLastActiveControllerType();
		List<LevelData> levels = worldData.Levels;
		object level = ((List<object>)(object)levels)[0];
		UILevelButton levelButton = GetLevelButton((LevelData)level);
		HandleLevelButtonSelected(levelButton);
	}

	private void HandlePrevWorldRequested()
	{
		SelectPrevWorld(resetSelection: false);
	}

	private void HandleNextWorldRequested()
	{
		SelectNextWorld(resetSelection: false);
	}

	private void RequestWorldOffset(int offset)
	{
		UIWorldButtonsPanel worldSelectPanel = m_WorldSelectPanel;
		LevelSelectData data = m_Data;
		int num = ((List<object>)(object)data.Worlds).IndexOf((object)worldSelectPanel.CurrentWorld);
	}

	private void HandleLevelRequested(LevelData data)
	{
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)data);
	}
}
