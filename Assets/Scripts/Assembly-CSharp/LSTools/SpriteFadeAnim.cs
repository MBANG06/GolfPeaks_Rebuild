using UnityEngine;

namespace LSTools
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpriteFadeAnim : CachedMonoBehaviour
	{
		[SerializeField]
		[Range(0.5f, 7f)]
		protected float m_AnimationDuration;

		[SerializeField]
		[Space]
		protected SpriteRenderer m_SpriteRenderer;

		[SerializeField]
		private AnimationCurve m_AlphaCurve;

		protected float m_AnimationStartTime;

		protected Color m_SpriteColor;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void UpdateAnimation()
		{
		}

		private void OnValidate()
		{
		}

		private void FindReferences()
		{
		}
	}
}
