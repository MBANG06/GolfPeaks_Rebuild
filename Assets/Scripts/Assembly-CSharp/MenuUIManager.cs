using UnityEngine;
using System;using LSTools;
public class MenuUIManager : AUIManager
{
	[SerializeField]
	private UIMainMenuHorizontalPanel m_HorizontalPanel;

	[SerializeField]
	private UIMainMenuVerticalPanel m_VerticalPanel;

	[SerializeField]
	[Header("Main Panel")]
	private UIMenuMainPanel m_MainPanel;

	[SerializeField]
	private UILevelSelectPanel m_LevelSelectPanel;

	[SerializeField]
	private UIMenuOptionsPanel m_OptionsPanel;

	[SerializeField]
	private UIMenuAchievementsPanel m_AchievementsPanel;

	[SerializeField]
	private UIYesNoPanel m_ClearSavePanel;

	[SerializeField]
	private UIYesNoPanel m_QuitConfirmPanel;

	[SerializeField]
	private UITransitionPanel m_TransitionPanel;

	public UIMainMenuHorizontalPanel HorizontalPanel 	{
		get
		{
			return m_HorizontalPanel;
		}
	}

	public UIMainMenuVerticalPanel VerticalPanel 	{
		get
		{
			return m_VerticalPanel;
		}
	}

	public AUIMainMenuPanel CurrentPanel => GolfManager.Instance.IsHorizontal ? (AUIMainMenuPanel)m_HorizontalPanel : (AUIMainMenuPanel)m_VerticalPanel;

	public UIMenuMainPanel MainPanel 	{
		get
		{
			return m_MainPanel;
		}
	}

	public UILevelSelectPanel LevelSelectPanel 	{
		get
		{
			return m_LevelSelectPanel;
		}
	}

	public UIMenuOptionsPanel OptionsPanel 	{
		get
		{
			return m_OptionsPanel;
		}
	}

	public UIMenuAchievementsPanel AchievementsPanel
	{
		get
		{
			return m_AchievementsPanel;
		}
	}

	public UIYesNoPanel ClearSavePanel 	{
		get
		{
			return m_ClearSavePanel;
		}
	}

	public UIYesNoPanel QuitConfirmPanel 	{
		get
		{
			return m_QuitConfirmPanel;
		}
	}

	public UITransitionPanel TransitionPanel 	{
		get
		{
			return m_TransitionPanel;
		}
	}

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
		AddPanel(m_HorizontalPanel);
		AddPanel(m_VerticalPanel);
		AddPanel(m_MainPanel);
		AddPanel(m_LevelSelectPanel);
		AddPanel(m_OptionsPanel);
		AddPanel(m_AchievementsPanel);
		AddPanel(m_ClearSavePanel);
		AddPanel(m_TransitionPanel);
		AddPanel(m_QuitConfirmPanel);
		PrepareMainPanel();
	}

	private void PrepareMainPanel()
	{
		bool isHorizontal = GolfManager.Instance.IsHorizontal;
		if (m_HorizontalPanel != null)
		{
			m_HorizontalPanel.SetVisibility(isHorizontal, force: false);
		}
		if (m_VerticalPanel != null)
		{
			m_VerticalPanel.SetVisibility(!isHorizontal, force: false);
		}
		ReparentMainPanel(isHorizontal);
	}

	private void ReparentMainPanel(bool isHorizontal)
	{
		AUIMainMenuPanel dirPanel = (isHorizontal ? (AUIMainMenuPanel)m_HorizontalPanel : (AUIMainMenuPanel)m_VerticalPanel);
		RectTransform mainPanelDir = dirPanel.MainPanelDir;
		m_MainPanel.Transform.SetParent(mainPanelDir);
		m_MainPanel.Transform.SetAsFirstSibling();
		m_MainPanel.ResizeAfterReparenting();
	}
}
