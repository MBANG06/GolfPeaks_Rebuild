using UnityEngine;

namespace LSTools
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpriteFadeAnim : CachedMonoBehaviour
	{
		[SerializeField]
		[Range(0.5f, 7f)]
		protected float m_AnimationDuration= 2f;

		[SerializeField]
		[Space]
		protected SpriteRenderer m_SpriteRenderer;

		[SerializeField]
		private AnimationCurve m_AlphaCurve= AnimationCurve.Linear(0f, 1f, 1f, 1f);

		protected float m_AnimationStartTime;

		protected Color m_SpriteColor;

		private void Awake()
		{
		}

		private void Update()
		{
			UpdateAnimation();
		}

		private void UpdateAnimation()
		{
		}

		private void OnValidate()
		{
			FindReferences();
		}

		private void FindReferences()
		{
		}
	}
}
