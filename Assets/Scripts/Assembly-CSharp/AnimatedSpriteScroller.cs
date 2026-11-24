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

	public AnimatedSpriteScroller()
	{
		m_FrameDuration = 1f / 12f;
		m_AnimationDuration = 1f;
	}

	protected override void Awake()
	{
		FindReferences();
		m_AnimationDuration = m_FrameDuration * (float)m_AnimationFrames.Count + 1f;
	}

	protected override void Update()
	{
		UpdateScroll();
		UpdateAnimation();
	}

	private void UpdateAnimation()
	{
		int num = Mathf.FloorToInt(m_AnimationTimer / m_FrameDuration);
		m_AnimationTimer += Time.deltaTime;
		if (m_AnimationTimer > m_AnimationDuration)
		{
			m_AnimationTimer -= m_AnimationDuration;
		}
		int num2 = Mathf.FloorToInt(m_AnimationTimer / m_FrameDuration);
		if (num != num2 && num2 < m_AnimationFrames.Count)
		{
			m_Material.mainTexture = m_AnimationFrames[num2];
		}
	}
}
