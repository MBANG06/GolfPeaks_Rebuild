using System.Collections.Generic;
using UnityEngine;

public class AnimatedSpriteScroller : SpriteScroller
{
	[SerializeField]
	private List<Texture2D> m_AnimationFrames;

	[SerializeField]
	private float m_FrameDuration;

	private float m_AnimationDuration;

	private float m_AnimationTimer;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	private void UpdateAnimation()
	{
	}
}
