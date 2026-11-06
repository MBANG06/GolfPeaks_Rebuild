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
	}

	private void SetSpriteData(BlockSpriteData data)
	{
	}
}
