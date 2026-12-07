using LSTools;public class RampBlock : ABlock
{
	protected override void HandleEnter(Ball ball)
	{
		if (ball.Air <= 0 && ball.Roll > 1)
		{
			EnterMoveAction action = new EnterMoveAction(this, ball);
			ball.AddAction(action);
			ball.Air = ball.Roll;
			ball.Roll = 0;
		}
		else
		{
			base.HandleEnter(ball);
		}
	}
}
