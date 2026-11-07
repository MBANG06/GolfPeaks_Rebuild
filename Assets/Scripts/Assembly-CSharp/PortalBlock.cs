using System;
using System.Runtime.CompilerServices;using LSTools;using UnityEngine;
public class PortalBlock : ABlock
{
	[NonSerialized]
	private PortalBlock m_ConnectedPortal;

	private bool m_HasBallExited;

	protected override void HandleSecondInitialization()
	{
		FindConnectedPortal();
	}

	protected override void HandleEnter(Ball ball)
	{
	}

	protected override void HandleExit(Ball ball)
	{
	}

	private void FindConnectedPortal()
	{
	}

	private void SetHasBallExited()
	{
		m_HasBallExited = true;
	}
}
