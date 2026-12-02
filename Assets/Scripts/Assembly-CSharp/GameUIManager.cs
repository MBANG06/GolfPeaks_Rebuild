using UnityEngine;
using LSTools;
public class GameUIManager : AUIManager
{
	[Header("Panels")]
	[SerializeField]
	private UIGameTouchPanel m_TouchPanel;

	[SerializeField]
	private UITopPanel m_TopPanel;

	[SerializeField]
	private UIHandPanel m_HandPanel;

	[SerializeField]
	private UIVictoryPanel m_VictoryPanel;

	[SerializeField]
	private UITutorialPanel m_TutorialPanel;

	[SerializeField]
	private UIYesNoPanel m_SkipConfirmPanel;

	[SerializeField]
	private UIGameDebugPanel m_DEBUGPanel;

	public UIGameTouchPanel TouchPanel 	{
		get
		{
			return m_TouchPanel;
		}
	}

	public UITopPanel TopPanel 	{
		get
		{
			return m_TopPanel;
		}
	}

	public UIHandPanel HandPanel 	{
		get
		{
			return m_HandPanel;
		}
	}

	public UIVictoryPanel VictoryPanel 	{
		get
		{
			return m_VictoryPanel;
		}
	}

	public UITutorialPanel TutorialPanel 	{
		get
		{
			return m_TutorialPanel;
		}
	}

	public UIYesNoPanel SkipConfirmPanel
	{
		get
		{
			return m_SkipConfirmPanel;
		}
	}

	public UIGameDebugPanel DEBUGPanel 	{
		get
		{
			return m_DEBUGPanel;
		}
	}

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
		AddPanel(m_TouchPanel);
		AddPanel(m_TopPanel);
		AddPanel(m_HandPanel);
		AddPanel(m_VictoryPanel);
		AddPanel(m_TutorialPanel);
		AddPanel(m_SkipConfirmPanel);
		AddPanel(m_DEBUGPanel);
	}
}
