using UnityEngine;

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
	private UIYesNoPanel m_ClearSavePanel;

	[SerializeField]
	private UIYesNoPanel m_QuitConfirmPanel;

	[SerializeField]
	private UITransitionPanel m_TransitionPanel;

	public UIMainMenuHorizontalPanel HorizontalPanel => null;

	public UIMainMenuVerticalPanel VerticalPanel => null;

	public AUIMainMenuPanel CurrentPanel => null;

	public UIMenuMainPanel MainPanel => null;

	public UILevelSelectPanel LevelSelectPanel => null;

	public UIMenuOptionsPanel OptionsPanel => null;

	public UIYesNoPanel ClearSavePanel => null;

	public UIYesNoPanel QuitConfirmPanel => null;

	public UITransitionPanel TransitionPanel => null;

	protected override void HandleInitialization()
	{
	}

	private void PrepareMainPanel()
	{
	}

	private void ReparentMainPanel(bool isHorizontal)
	{
	}
}
