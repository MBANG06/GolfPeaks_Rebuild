using LSTools;using UnityEngine;public class SandBlock : ABlock
{
	protected override void HandleEnter(Ball ball)
	{
		base.HandleEnter(ball);
		if (ball.InAir)
		{
			return;
		}
		ball.AddAction(new PlaySFXAction(ESFXType.SandStop));
		if (ball.Roll < 1)
		{
			return;
		}
		ball.Roll = 0;
		ball.AddAction(new SandRollMoveAction(this, ball));
	}

	protected override void HandleExit(Ball ball)
	{
		if (ball.Air > 0)
		{
			if (ball.StartMoveBlock == this)
			{
				ball.AddAction(new PlaySFXAction(ESFXType.SandLaunch));
			}
			base.HandleExit(ball);
			return;
		}
		ball.Roll = 0;
		ball.AddAction(new PlaySFXAction(ESFXType.SandStop));
		ball.AddAction(new SandRollMoveAction(this, ball));
	}
}
