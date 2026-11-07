using UnityEngine;public class SpringAnimateBounceAction : ABlockAction
{
	private bool m_SmallBounce;

	public SpringAnimateBounceAction(ABlock block, bool smallBounce)
		: base(null)
	{
	}

	public override void HandleStart()
	{
	}
}
