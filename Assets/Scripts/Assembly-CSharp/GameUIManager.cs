using UnityEngine;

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
	private UIGameDebugPanel m_DEBUGPanel;

	public UIGameTouchPanel TouchPanel => null;

	public UITopPanel TopPanel => null;

	public UIHandPanel HandPanel => null;

	public UIVictoryPanel VictoryPanel => null;

	public UITutorialPanel TutorialPanel => null;

	public UIGameDebugPanel DEBUGPanel => null;

	protected override void HandleInitialization()
	{
	}
}
