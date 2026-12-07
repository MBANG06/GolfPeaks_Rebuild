using LSTools;
using UnityEngine;
using System;
using System.Collections.Generic;
public class UITutorialPanel : AUIPanel
{
	public readonly AEvent OnCloseRequested;

	[SerializeField]
	private UITutorialWindow m_UndoPanel;

	private UIGameTouchPanel m_TouchPanel;

	private UIHandPanel m_HandPanel;

	private LevelManager m_LevelMgr;

	private UITutorialWindow m_CurrentWindow;

	private UITutorialWindow m_TargetWindowPrefab;

	private bool m_SpawnedWindow;

	private float m_WindowSpawnTimer;

	private float m_WindowShowTimer;

	private bool m_IsAiming;

	private const float WINDOW_SPAWN_DELAY = 1.3f;

	private const float WINDOW_SHOW_DELAY = 1.5f;

	public override void Initialize()
	{
		base.Initialize();
		GameUIManager uI = GolfManager.Instance.Game.UI;
		m_TouchPanel = uI.TouchPanel;
		m_HandPanel = uI.HandPanel;
		m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		m_UndoPanel.Initialize();
		SetUndoPanelVisibility(set: false);
		m_Binder.Bind(m_LevelMgr.OnLevelLoaded, HandleLevelLoaded);
	}

	protected override void Update()
	{
		base.Update();
		if (IsVisible)
		{
			UpdateWindowSpawning();
			UpdateWindowHide();
		}
	}

	public void SetUndoPanelVisibility(bool set)
	{
		if (m_UndoPanel != null)
		{
			m_UndoPanel.SetVisibility(set);
		}
	}

	public void RequestWindowSpawn(UITutorialWindow windowPrefab)
	{
		DespawnCurrentWindow();
		if (windowPrefab != null)
		{
			m_TargetWindowPrefab = windowPrefab;
			m_WindowSpawnTimer = 0f;
			m_WindowShowTimer = 0f;
			m_SpawnedWindow = false;
		}
	}

	private void SpawnTargetWindow()
	{
		if (m_TargetWindowPrefab != null)
		{
			m_CurrentWindow = UnityEngine.Object.Instantiate(m_TargetWindowPrefab, Transform);
			m_CurrentWindow.Initialize();
			m_CurrentWindow.SetVisibility(!m_TouchPanel.IsAiming);
			m_WindowShowTimer = WINDOW_SHOW_DELAY;
		}
		m_SpawnedWindow = true;
		m_TargetWindowPrefab = null;
	}

	public void DespawnCurrentWindow()
	{
		if (m_CurrentWindow != null)
		{
			m_CurrentWindow.Hide();
			GameObject obj = m_CurrentWindow.gameObject;
			UnityEngine.Object.Destroy(obj);
			m_CurrentWindow = null;
		}
		m_TargetWindowPrefab = null;
	}

	private void UpdateWindowSpawning()
	{
		if (!m_SpawnedWindow)
		{
			m_WindowSpawnTimer += Time.deltaTime;
			if (m_WindowSpawnTimer > WINDOW_SPAWN_DELAY)
			{
				SpawnTargetWindow();
			}
		}
	}

	private void UpdateWindowHide()
	{
		if (!m_SpawnedWindow || !(m_CurrentWindow != null))
		{
			return;
		}
		switch (m_CurrentWindow.HideReason)
		{
		case ETutorialHideReason.PlayerAim:
			UpdateWindowHideAim();
			break;
		case ETutorialHideReason.CardSelection:
			UpdateWindowHideSelection();
			break;
		case ETutorialHideReason.CardUsed:
			UpdateWindowHideCardUsed();
			break;
		}
	}

	private void UpdateWindowHideAim()
	{
		if (!m_CurrentWindow.IsVisible)
		{
			if (!m_TouchPanel.IsAiming)
			{
				m_WindowShowTimer -= Time.deltaTime;
				if (m_WindowShowTimer <= 0f && m_LevelMgr != null && m_LevelMgr.CurrentUndoStack.Count == 0)
				{
					m_CurrentWindow.Show();
				}
				return;
			}
		}
		m_WindowShowTimer = WINDOW_SHOW_DELAY;
		if (m_CurrentWindow.IsVisible && m_TouchPanel.IsAiming)
		{
			m_CurrentWindow.Hide();
		}
	}

	private void UpdateWindowHideSelection()
	{
		if (!m_CurrentWindow.IsVisible)
		{
			if (m_HandPanel.SelectedCard == null)
			{
				m_WindowShowTimer -= Time.deltaTime;
				if (m_WindowShowTimer <= 0f && m_LevelMgr != null && m_LevelMgr.CurrentUndoStack.Count == 0)
				{
					m_CurrentWindow.Show();
				}
				return;
			}
		}
		m_WindowShowTimer = WINDOW_SHOW_DELAY;
		if (m_CurrentWindow.IsVisible && m_HandPanel.SelectedCard != null)
		{
			m_CurrentWindow.Hide();
		}
	}

	private void UpdateWindowHideCardUsed()
	{
		if (m_CurrentWindow.IsVisible)
		{
			m_WindowShowTimer = WINDOW_SHOW_DELAY;
			if (m_CurrentWindow.IsVisible && m_LevelMgr != null && m_LevelMgr.CurrentUndoStack.Count >= 1)
			{
				m_CurrentWindow.Hide();
			}
			return;
		}
		m_WindowShowTimer -= Time.deltaTime;
		if (m_WindowShowTimer <= 0f && m_LevelMgr != null && m_LevelMgr.CurrentUndoStack.Count == 0)
		{
			m_CurrentWindow.Show();
		}
	}

	private void HandleLevelLoaded(Level level)
	{
		SetUndoPanelVisibility(set: false);
	}

	private void HandleWindowCloseRequested()
	{
		OnCloseRequested.Invoke();
	}

	public UITutorialPanel()
	{
		OnCloseRequested = new AEvent();
	}
}
