using LSTools;
using UnityEngine;
public class LoadState : AGameState
{
	public AEvent OnLoadFinished;

	private bool m_IsRestarting;

	private bool m_IsFromMain;

	private LevelData m_LevelData;

	public LoadState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleLeave(AState nextState)
	{
	}

	public void SetLevelData(LevelData data, bool isRestarting, bool isFromMain)
	{
		m_LevelData = data;
		m_IsRestarting = isRestarting;
		m_IsFromMain = isFromMain;
	}
}
