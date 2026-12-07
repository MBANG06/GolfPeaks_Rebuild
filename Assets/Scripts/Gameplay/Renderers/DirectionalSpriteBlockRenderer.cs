using System;
using LSTools;
using UnityEngine;

public class DirectionalSpriteBlockRenderer : ASpriteBlockRenderer
{
	[Serializable]
	public struct BlockSpriteData
	{
		public Sprite Sprite;

		public bool FlipX;

		public bool FlipY;
	}

	[SerializeField]
	private bool m_UseDirectionOverride;

	[SerializeField]
	[Conditional("m_UseDirectionOverride")]
	private BlockSpriteData m_NWSprite;

	[Conditional("m_UseDirectionOverride")]
	[SerializeField]
	private BlockSpriteData m_NESprite;

	[SerializeField]
	[Conditional("m_UseDirectionOverride")]
	private BlockSpriteData m_SESprite;

	[Conditional("m_UseDirectionOverride")]
	[SerializeField]
	private BlockSpriteData m_SWSprite;

	public override void Initialize(ABlock block)
	{
		m_Block = block;
		FindReferences();
		if (!m_UseDirectionOverride)
		{
			return;
		}
		switch (block.Data.Direction)
		{
		case EDirection.NW:
			SetSpriteData(m_NWSprite);
			break;
		case EDirection.NE:
			SetSpriteData(m_NESprite);
			break;
		case EDirection.SE:
			SetSpriteData(m_SESprite);
			break;
		case EDirection.SW:
			SetSpriteData(m_SWSprite);
			break;
		}
	}

	private void SetSpriteData(BlockSpriteData data)
	{
		if (m_Renderer == null)
		{
			return;
		}
		m_Renderer.sprite = data.Sprite;
		m_Renderer.flipX = data.FlipX;
		m_Renderer.flipY = data.FlipY;
	}
}
