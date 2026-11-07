using LSTools;
using UnityEngine;
public class PlayMenuTransitionState : AGameState
{
	public readonly AEvent OnFinished;

	private bool m_StartedCameraOutro;

	private bool m_FinishedTimer;

	private float m_Timer;

	private const float CAMERA_DURATION = 1.2f;

	public PlayMenuTransitionState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleUpdate()
	{
	}
}
