using UnityEngine;
using LSTools;
public class SpringBlock : ABlock
{
	[SerializeField]
	private Animator m_Animator;

	private const string ANIM_BOUNCE_TRIGGER = "SetBounce";

	private const string ANIM_SMALL_BOUNCE_TRIGGER = "SetSmallBounce";

	protected override void HandleEnter(Ball ball)
	{
		if (ball.Air > 0)
		{
			base.HandleEnter(ball);
			return;
		}
		ball.AddAction(new EnterMoveAction(this, ball));
		int roll = ball.Roll;
		if (roll < 1)
		{
			ball.AddAction(new SpringAnimateBounceAction(this, smallBounce: true));
			ball.AddAction(new SmallBounceMoveAction(this, ball));
			return;
		}
		ball.AddAction(new SpringAnimateBounceAction(this, smallBounce: false));
		ball.LastSafeBlock = this;
		ball.Air = roll;
		ball.Roll = 0;
	}

	protected override void HandleReset()
	{
		if (m_Animator != null && m_Animator.isInitialized)
		{
			m_Animator.Rebind();
		}
		GolfManager.StopSFX(ESFXType.SpringSmall);
		GolfManager.StopSFX(ESFXType.SpringLarge);
	}

	public void PlaySmallBounce()
	{
		if (m_Animator != null)
		{
			m_Animator.SetTrigger(ANIM_SMALL_BOUNCE_TRIGGER);
		}
		GolfManager.PlaySFX(ESFXType.SpringSmall);
	}

	public void PlayBounce()
	{
		if (m_Animator != null)
		{
			m_Animator.SetTrigger(ANIM_BOUNCE_TRIGGER);
		}
		GolfManager.PlaySFX(ESFXType.SpringLarge);
	}
}
