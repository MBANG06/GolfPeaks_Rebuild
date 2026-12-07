using LSTools;
using UnityEngine;

public class PlayMenuTransitionState : AGameState
{
	public readonly AEvent OnFinished = new AEvent();

	private bool m_FinishedTimer;

	private float m_Timer;

	private const float CAMERA_DURATION = 1.2f;

	public PlayMenuTransitionState()
		: base(EGameStateID.PlayMenuTransitionState)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		GameManager game = (GolfManager.Instance != null) ? GolfManager.Instance.Game : null;
		if (game != null)
		{
			if (game.Camera != null)
			{
				bool reduceMotion = GolfManager.Instance.Options != null && GolfManager.Instance.Options.IsReduceMotionOn;
				game.Camera.SetCameraOutro(reduceMotion);
			}
			if (game.LevelMgr != null)
			{
				game.LevelMgr.ClearCards(false);
			}
			if (game.UI != null)
			{
				if (game.UI.TopPanel != null)
				{
					game.UI.TopPanel.Hide();
				}
				if (game.UI.TutorialPanel != null)
				{
					game.UI.TutorialPanel.DespawnCurrentWindow();
				}
			}
		}
		m_FinishedTimer = false;
		m_Timer = 0f;
		AudioManager audio = (GolfManager.Instance != null) ? GolfManager.Instance.Audio : null;
		if (audio != null)
		{
			audio.FadeOutMusic();
		}
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		if (!m_FinishedTimer && m_Timer >= CAMERA_DURATION)
		{
			m_FinishedTimer = true;
			OnFinished.Invoke();
		}
		m_Timer += Time.deltaTime;
	}
}
