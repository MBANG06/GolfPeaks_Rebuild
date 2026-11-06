using UnityEngine;

public class QuicksandBlock : ABlock
{
	[SerializeField]
	private SpriteScroller m_SandAnimScroller;

	[SerializeField]
	private Animator m_Animator;

	private const string ANIM_SWALLOW_TRIGGER = "IsSwallow";

	public override bool CanBeSafe => false;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleEnter(Ball ball)
	{
	}

	protected override void HandleReset()
	{
	}

	public void PlaySwallowAnim()
	{
	}
}
