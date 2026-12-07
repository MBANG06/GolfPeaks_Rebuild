using LSTools;
using UnityEngine;
using System;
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

	private static readonly Vector2 OUTLINE_BLEND_DEFAULT = new Vector2(0.1f, 1f);

	private static readonly Vector2 OUTLINE_BLEND_PILLAR = new Vector2(0.1f, 0.6f);

	private const int BLACK_PILLAR_HOLE_DIFF = -30;

	public override void Initialize(ABlock block)
	{
		base.Initialize(block);
		FindReferences();
		m_Block = block;
		if (m_IsBlackPillar)
		{
			CheckBlackPillar();
		}
		else
		{
			bool flag = CheckBlend(m_OutlineBlendDirection);
			if (m_IsPillar)
			{
				flag |= CheckBlend(m_PillarBlendDirection);
			}
			SetOutlineBlend(flag);
		}
		if (m_PushBackIfHigherNeighbor)
		{
			HandleHigherNeighborPushback(m_OutlineBlendDirection);
		}
	}

	private void CheckBlackPillar()
	{
		int neighborElevation = GetNeighborElevation(m_PillarBlendDirection);
		int neighborElevation2 = GetNeighborElevation(m_OutlineBlendDirection);
		int ownElevation = GetOwnElevation();
		bool flag = ownElevation > neighborElevation && ownElevation > neighborElevation2;
		gameObject.SetActive(flag);
		if (flag && m_Renderer != null)
		{
			Vector2 size = m_Renderer.size;
			size.y = (float)(ownElevation - Math.Max(neighborElevation, neighborElevation2)) * 0.5f;
			m_Renderer.size = size;
		}
	}

	private int GetNeighborElevation(EDirection dir)
	{
		ABlock neighborBlock = m_Block.GetNeighborBlock(DirectionHelper.GetRotatedDirection(dir, m_Block.Data.Direction));
		if (neighborBlock == null)
		{
			return BLACK_PILLAR_HOLE_DIFF;
		}
		if (neighborBlock.IsHole)
		{
			return BLACK_PILLAR_HOLE_DIFF;
		}
		int elevation = neighborBlock.Data.Elevation;
		if (neighborBlock.IsSloped)
		{
			DirectionHelper.GetReverseDirection(DirectionHelper.GetRotatedDirection(m_PillarBlendDirection, neighborBlock.Data.Direction));
		}
		return elevation;
	}

	private int GetOwnElevation()
	{
		int elevation = m_Block.Data.Elevation;
		if (m_Block.IsSloped)
		{
			DirectionHelper.GetReverseDirection(DirectionHelper.GetRotatedDirection(m_PillarBlendDirection, m_Block.Data.Direction));
		}
		return elevation;
	}

	private bool CheckBlend(EDirection dir)
	{
		EDirection rotatedDirection = DirectionHelper.GetRotatedDirection(dir, m_Block.Data.Direction);
		ABlock neighborBlock = m_Block.GetNeighborBlock(rotatedDirection);
		if (!(neighborBlock != null))
		{
			return false;
		}
		if (neighborBlock.TerrainType != m_Block.TerrainType)
		{
			return false;
		}
		if (m_IsPillar)
		{
			return true;
		}
		if (!m_IsSlopeLine || m_Block.Data.Direction == rotatedDirection)
		{
			return CheckDirectionBlend(neighborBlock, dir, 0, 0, -1);
		}
		if (neighborBlock.Data.Direction == DirectionHelper.GetReverseDirection(rotatedDirection))
		{
			return CheckDirectionBlend(neighborBlock, dir, 1, 1, 0);
		}
		if (!neighborBlock.IsSloped)
		{
			return false;
		}
		if (neighborBlock.Data.Direction != m_Block.Data.Direction)
		{
			return false;
		}
		return m_Block.GetVisualElevation() == neighborBlock.GetVisualElevation();
	}

	private bool CheckDirectionBlend(ABlock neighbor, EDirection direction, int noSlopeOffset, int reverseOffset, int rotatedOffset)
	{
		EDirection rotatedDirection = DirectionHelper.GetRotatedDirection(direction, m_Block.Data.Direction);
		EDirection reverseDirection = DirectionHelper.GetReverseDirection(rotatedDirection);
		if (!neighbor.IsSloped)
		{
			return m_Block.GetVisualElevation() == neighbor.GetVisualElevation() + noSlopeOffset;
		}
		EDirection direction2 = neighbor.Data.Direction;
		if (m_Block.GetVisualElevation() == neighbor.GetVisualElevation() + reverseOffset && direction2 == reverseDirection)
		{
			return true;
		}
		if (direction2 != rotatedDirection)
		{
			return false;
		}
		return m_Block.GetVisualElevation() == neighbor.GetVisualElevation() + rotatedOffset;
	}

	[ContextMenu("Verify Neighbor Blend")]
	private void VerifyNeighborBlend()
	{
		bool flag = CheckBlend(m_OutlineBlendDirection);
	}

	[ContextMenu("Verify Pillar Blend")]
	private void VerifyPillarBlend()
	{
		bool flag = CheckBlend(m_PillarBlendDirection);
	}

	[ContextMenu("Verify Black Pillar Blend")]
	private void VerifyBlackPillarBlend()
	{
		CheckBlackPillar();
	}

	private void SetOutlineBlend(bool set)
	{
		if (m_Renderer == null)
		{
			return;
		}
		float a = m_IsPillar ? (set ? OUTLINE_BLEND_PILLAR.x : OUTLINE_BLEND_PILLAR.y) : (set ? OUTLINE_BLEND_DEFAULT.x : OUTLINE_BLEND_DEFAULT.y);
		m_Renderer.color = new Color(0f, 0f, 0f, a);
	}

	private void HandleHigherNeighborPushback(EDirection dir)
	{
		ABlock neighborBlock = m_Block.GetNeighborBlock(DirectionHelper.GetRotatedDirection(dir, m_Block.Data.Direction));
		if (neighborBlock == null)
		{
			return;
		}
		if (neighborBlock.Data.Elevation > m_Block.Data.Elevation)
		{
			Vector3 localPosition = base.Transform.localPosition;
			localPosition.z = 0f - localPosition.z;
			base.Transform.localPosition = localPosition;
		}
	}
}
