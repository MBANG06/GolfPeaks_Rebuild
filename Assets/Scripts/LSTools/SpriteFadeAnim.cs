using UnityEngine;

namespace LSTools
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpriteFadeAnim : CachedMonoBehaviour
	{
		[SerializeField]
		[Range(0.5f, 7f)]
		protected float m_AnimationDuration = 2f;

		[SerializeField]
		[Space]
		protected SpriteRenderer m_SpriteRenderer;

		[SerializeField]
		private AnimationCurve m_AlphaCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		protected float m_AnimationStartTime;

		protected Color m_SpriteColor = new Color(1f, 1f, 1f, 1f);

		private void Awake()
		{
			m_AnimationStartTime = Time.time;
			FindReferences();
			if (m_SpriteRenderer != null)
			{
				m_SpriteColor = m_SpriteRenderer.color;
			}
		}

		private void Update()
		{
			UpdateAnimation();
		}

		private void UpdateAnimation()
		{
			if (m_SpriteRenderer != null)
			{
				float ratio = ((Time.time - m_AnimationStartTime) % m_AnimationDuration) / m_AnimationDuration;
				Color color = m_SpriteColor;
				color.a = m_AlphaCurve.Evaluate(ratio);
				m_SpriteRenderer.color = color;
			}
		}

		private void OnValidate()
		{
			FindReferences();
		}

		private void FindReferences()
		{
			if (m_SpriteRenderer == null)
			{
				m_SpriteRenderer = GetComponent<SpriteRenderer>();
			}
		}
	}
}
