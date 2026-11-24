public class SpringAnimateBounceAction : ABlockAction
{
	private bool m_SmallBounce;

	public SpringAnimateBounceAction(ABlock block, bool smallBounce)
		: base(block)
	{
		m_SmallBounce = smallBounce;
	}

	public override void HandleStart()
	{
		SpringBlock springBlock = m_Block as SpringBlock;
		if (springBlock != null)
		{
			if (m_SmallBounce)
			{
				springBlock.PlaySmallBounce();
			}
			else
			{
				springBlock.PlayBounce();
			}
		}
	}
}
