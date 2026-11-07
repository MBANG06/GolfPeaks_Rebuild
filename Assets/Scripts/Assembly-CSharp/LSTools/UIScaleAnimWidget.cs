using UnityEngine;

namespace LSTools
{
	public class UIScaleAnimWidget : AUIAnimWidget
	{
		[Space]
		[SerializeField]
		protected RectTransform m_AnimTransform;

		[SerializeField]
		private AnimationCurve m_AnimCurve= AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		private Vector3 m_ScaleOffset;

		private Vector3 m_InitialScale;

		protected override void Awake()
		{
			base.FindReferences();
			Vector3 localScale = m_AnimTransform.localScale;
			Vector3 initialScale = default;
			m_InitialScale = initialScale;
		}

		protected override void HandleAnimation(float ratio)
		{
		}
	}
}
