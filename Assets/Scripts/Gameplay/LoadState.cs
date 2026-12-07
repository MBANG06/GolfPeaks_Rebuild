using LSTools;
using UnityEngine;
public class LoadState : AGameState
{
	public AEvent OnLoadFinished;

	private bool m_IsRestarting;

	private bool m_IsFromMain;

	private LevelData m_LevelData;

	public LoadState()
		: base(EGameStateID.Load)
	{
		OnLoadFinished = new AEvent();
	}

	protected override void HandleEnter(AState prevState)
	{
		GameManager game = GolfManager.Instance.Game;
		if (game != null && game.LevelMgr != null)
		{
			game.LevelMgr.LoadLevel(m_LevelData, isReloading: false);
			if (game.Camera != null)
			{
				game.Camera.SetCameraIntro(m_LevelData, m_IsFromMain, m_IsRestarting, GolfManager.Instance.Options != null && GolfManager.Instance.Options.IsReduceMotionOn);
			}
			if (m_LevelData != null)
			{
				if (game.UI != null && game.UI.TutorialPanel != null)
				{
					game.UI.TutorialPanel.RequestWindowSpawn(m_LevelData.TutorialWindow);
				}
				if (m_LevelData.ParentWorld != null && GolfManager.Instance.Audio != null && GolfManager.Instance.Audio.MusicPlayer != null)
				{
					GolfManager.Instance.Audio.MusicPlayer.PlayClip(m_LevelData.ParentWorld.BGMusic);
				}
				if (GolfManager.Instance.Save != null)
				{
					GolfManager.Instance.Save.LastPlayedLevel = m_LevelData.GetDisplayName();
				}
			}
		}
		OnLoadFinished.Invoke();
	}

	protected override void HandleLeave(AState nextState)
	{
		base.HandleLeave(nextState);
	}

	public void SetLevelData(LevelData data, bool isRestarting, bool isFromMain)
	{
		m_LevelData = data;
		m_IsRestarting = isRestarting;
		m_IsFromMain = isFromMain;
	}
}
