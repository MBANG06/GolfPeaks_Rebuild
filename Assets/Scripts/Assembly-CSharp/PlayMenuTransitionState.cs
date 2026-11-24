using LSTools;
using UnityEngine;

public class PlayMenuTransitionState : AGameState
{
	public readonly AEvent OnFinished = new AEvent();

	private bool m_StartedCameraOutro;

	private bool m_FinishedTimer;

	private float m_Timer;

	private const float CAMERA_DURATION = 1.2f;

	public PlayMenuTransitionState()
		: base(EGameStateID.PlayMenuTransitionState)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		GameManager game = GolfManager.Instance.Game;
		if (game != null)
		{
			if (game.Camera != null)
			{
				game.Camera.SetCameraOutro(GolfManager.Instance.Options.IsReduceMotionOn);
			}
			game.LevelMgr.ClearCards(false);
			game.UI.TopPanel.Hide();
			game.UI.TutorialPanel.DespawnCurrentWindow();
		}
		m_StartedCameraOutro = false;
		m_FinishedTimer = false;
		m_Timer = 0f;
		AudioManager audio = GolfManager.Instance.Audio;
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
