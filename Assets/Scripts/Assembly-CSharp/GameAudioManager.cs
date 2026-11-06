using UnityEngine;

public class GameAudioManager : AudioManager
{
	[Space]
	[SerializeField]
	private AudioSource m_CameraIntroSFX;

	[SerializeField]
	private AudioSource m_CameraOutroSFX;

	[SerializeField]
	[Header("Ball")]
	private AudioSource m_BallRollHitSFX;

	[SerializeField]
	private AudioSource m_BallAirHitSFX;

	[SerializeField]
	private AudioSource m_BallRolloverSFX;

	[SerializeField]
	private AudioSource m_BallWallBounceSFX;

	[SerializeField]
	private AudioSource m_BallFallShortSFX;

	[SerializeField]
	private AudioSource m_BallFallAbyssSFX;

	[SerializeField]
	[Header("Blocks")]
	private AudioSource m_EndEnterSFX;

	[SerializeField]
	private AudioSource m_EndConfetti;

	[SerializeField]
	private AudioSource m_SandStopSFX;

	[SerializeField]
	private AudioSource m_SandLaunchSFX;

	[SerializeField]
	private AudioSource m_QuicksandSwallowSFX;

	[SerializeField]
	private AudioSource m_WaterSplashSFX;

	[SerializeField]
	private AudioSource m_SpringSmallSFX;

	[SerializeField]
	private AudioSource m_SpringLargeSFX;

	[SerializeField]
	private AudioSource m_PortalEnterSFX;

	[SerializeField]
	private AudioSource m_PortalExitSFX;

	[SerializeField]
	private AudioSource m_ConveyorSFX;

	[SerializeField]
	private AudioSource m_IceSlideSFX;

	[Header("Game UI")]
	[SerializeField]
	private AudioSource m_WorldCompleteSFX;

	[SerializeField]
	private AudioSource m_CardSelectSFX;

	[SerializeField]
	private AudioSource m_CardClickSFX;

	[SerializeField]
	private AudioSource m_CardRemoveSFX;

	[SerializeField]
	private AudioSource m_CardInvalidSFX;

	[SerializeField]
	private AudioSource m_UndoSFX;

	[SerializeField]
	private AudioSource m_RestartSFX;

	protected override AudioSource GetSourceSFX(ESFXType type)
	{
		return null;
	}
}
