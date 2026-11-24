using LSTools;
using UnityEngine;
public class UnloadState : AGameState
{
	public readonly AEvent OnUnloadFinished;

	private bool m_IsReloading;

	public UnloadState()
		: base(EGameStateID.Unload)
	{
		OnUnloadFinished = new AEvent();
	}

	protected override void HandleEnter(AState prevState)
	{
		GameManager game = GolfManager.Instance.Game;
		if (game != null)
		{
			if (game.LevelMgr != null)
			{
				game.LevelMgr.UnloadLevel(isReloading: false);
			}
			game.UI.TutorialPanel.DespawnCurrentWindow();
		}
		OnUnloadFinished.Invoke();
	}

	protected override void HandleLeave(AState nextState)
	{
	}

	public void SetReloading(bool isReloading)
	{
		m_IsReloading = isReloading;
	}
}
