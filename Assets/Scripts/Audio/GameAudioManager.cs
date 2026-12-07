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
		AudioSource audioSource = null;
		switch (type)
		{
		case ESFXType.ButtonSelect:
			audioSource = m_ButtonSelectSFX;
			break;
		case ESFXType.ButtonClick:
			audioSource = m_ButtonClickSFX;
			break;
		case ESFXType.ButtonInvalid:
			audioSource = m_ButtonInvalidSFX;
			break;
		case ESFXType.LevelButtonSelect:
			audioSource = m_LevelButtonSelectSFX;
			break;
		case ESFXType.LevelButtonClick:
			audioSource = m_LevelButtonClickSFX;
			break;
		}
		if (audioSource != null)
		{
			return audioSource;
		}
		switch (type)
		{
		case ESFXType.CameraIntro:
			return m_CameraIntroSFX;
		case ESFXType.CameraOutro:
			return m_CameraOutroSFX;
		case ESFXType.EndConfetti:
			return m_EndConfetti;
		case ESFXType.BallRollHit:
			return m_BallRollHitSFX;
		case ESFXType.BallAirHit:
			return m_BallAirHitSFX;
		case ESFXType.BallRollover:
			return m_BallRolloverSFX;
		case ESFXType.BallWallBounce:
			return m_BallWallBounceSFX;
		case ESFXType.BallFallShort:
			return m_BallFallShortSFX;
		case ESFXType.BallFallAbyss:
			return m_BallFallAbyssSFX;
		case ESFXType.EndEnter:
			return m_EndEnterSFX;
		case ESFXType.SandStop:
			return m_SandStopSFX;
		case ESFXType.SandLaunch:
			return m_SandLaunchSFX;
		case ESFXType.QuicksandSwallow:
			return m_QuicksandSwallowSFX;
		case ESFXType.WaterSplash:
			return m_WaterSplashSFX;
		case ESFXType.SpringSmall:
			return m_SpringSmallSFX;
		case ESFXType.SpringLarge:
			return m_SpringLargeSFX;
		case ESFXType.PortalEnter:
			return m_PortalEnterSFX;
		case ESFXType.PortalExit:
			return m_PortalExitSFX;
		case ESFXType.Conveyor:
			return m_ConveyorSFX;
		case ESFXType.IceSlide:
			return m_IceSlideSFX;
		case ESFXType.WorldComplete:
			return m_WorldCompleteSFX;
		case ESFXType.CardSelect:
			return m_CardSelectSFX;
		case ESFXType.CardClick:
			return m_CardClickSFX;
		case ESFXType.CardRemove:
			return m_CardRemoveSFX;
		case ESFXType.CardInvalid:
			return m_CardInvalidSFX;
		case ESFXType.Undo:
			return m_UndoSFX;
		case ESFXType.Restart:
			return m_RestartSFX;
		}
		return null;
	}

	public GameAudioManager()
	{
	}
}
