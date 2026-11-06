using UnityEngine;

public class SpringBlock : ABlock
{
	[SerializeField]
	private Animator m_Animator;

	private const string ANIM_BOUNCE_TRIGGER = "SetBounce";

	private const string ANIM_SMALL_BOUNCE_TRIGGER = "SetSmallBounce";

	protected override void HandleEnter(Ball ball)
	{
	}

	protected override void HandleReset()
	{
	}

	public void PlaySmallBounce()
	{
	}

	public void PlayBounce()
	{
	}
}
