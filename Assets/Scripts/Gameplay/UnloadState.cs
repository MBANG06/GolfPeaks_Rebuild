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
		GameManager game = (GolfManager.Instance != null) ? GolfManager.Instance.Game : null;
		if (game != null)
		{
			if (game.LevelMgr != null)
			{
				game.LevelMgr.UnloadLevel(isReloading: m_IsReloading);
			}
			if (game.UI != null && game.UI.TutorialPanel != null)
			{
				game.UI.TutorialPanel.DespawnCurrentWindow();
			}
		}
		OnUnloadFinished.Invoke();
	}

	protected override void HandleLeave(AState nextState)
	{
		base.HandleLeave(nextState);
	}

	public void SetReloading(bool isReloading)
	{
		m_IsReloading = isReloading;
	}
}
