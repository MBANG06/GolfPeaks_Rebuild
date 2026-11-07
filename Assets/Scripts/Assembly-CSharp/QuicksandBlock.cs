using UnityEngine;
using LSTools;
public class QuicksandBlock : ABlock
{
	[SerializeField]
	private SpriteScroller m_SandAnimScroller;

	[SerializeField]
	private Animator m_Animator;

	private const string ANIM_SWALLOW_TRIGGER = "IsSwallow";

	public override bool CanBeSafe 	{
		get
		{
			return false;
		}
	}

	protected override void HandleInitialization()
	{
		m_SandAnimScroller.Initialize(this);
	}

	protected override void HandleEnter(Ball ball)
	{
	}

	protected override void HandleReset()
	{
		if (m_Animator != null && m_Animator.isInitialized)
		{
			m_Animator.Rebind();
		}
		GolfManager.StopSFX(ESFXType.QuicksandSwallow);
	}

	public void PlaySwallowAnim()
	{
	}
}
