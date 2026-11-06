using LSTools;
using UnityEngine;

public class OutlineSpriteBlockRenderer : ASpriteBlockRenderer
{
	[SerializeField]
	private bool m_IsPillar;

	[SerializeField]
	private bool m_IsBlackPillar;

	[SerializeField]
	private bool m_IsSlopeLine;

	[SerializeField]
	private bool m_PushBackIfHigherNeighbor;

	[SerializeField]
	private EDirection m_OutlineBlendDirection;

	[SerializeField]
	[Conditional("m_IsPillar")]
	private EDirection m_PillarBlendDirection;

	private new ABlock m_Block;

	private static readonly Vector2 OUTLINE_BLEND_DEFAULT;

	private static readonly Vector2 OUTLINE_BLEND_PILLAR;

	private const int BLACK_PILLAR_HOLE_DIFF = -30;

	public override void Initialize(ABlock block)
	{
	}

	private void CheckBlackPillar()
	{
	}

	private int GetNeighborElevation(EDirection dir)
	{
		return 0;
	}

	private int GetOwnElevation()
	{
		return 0;
	}

	private bool CheckBlend(EDirection dir)
	{
		return false;
	}

	private bool CheckDirectionBlend(ABlock neighbor, EDirection direction, int noSlopeOffset, int reverseOffset, int rotatedOffset)
	{
		return false;
	}

	[ContextMenu("Verify Neighbor Blend")]
	private void VerifyNeighborBlend()
	{
	}

	[ContextMenu("Verify Pillar Blend")]
	private void VerifyPillarBlend()
	{
	}

	[ContextMenu("Verify Black Pillar Blend")]
	private void VerifyBlackPillarBlend()
	{
	}

	private void SetOutlineBlend(bool set)
	{
	}

	private void HandleHigherNeighborPushback(EDirection dir)
	{
	}
}
