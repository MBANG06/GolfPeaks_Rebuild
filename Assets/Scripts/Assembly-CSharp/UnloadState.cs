using LSTools;
using UnityEngine;
public class UnloadState : AGameState
{
	public readonly AEvent OnUnloadFinished;

	private bool m_IsReloading;

	public UnloadState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleLeave(AState nextState)
	{
	}

	public void SetReloading(bool isReloading)
	{
		m_IsReloading = isReloading;
	}
}
