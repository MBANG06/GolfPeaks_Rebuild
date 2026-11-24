using UnityEngine;

namespace LSTools
{
	public class UIScaleAnimWidget : AUIAnimWidget
	{
		[Space]
		[SerializeField]
		protected RectTransform m_AnimTransform;

		[SerializeField]
		private AnimationCurve m_AnimCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		private Vector3 m_ScaleOffset = new Vector3(0.7f, 0.4f, 0f);

		private Vector3 m_InitialScale = Vector3.one;

		protected override void Awake()
		{
			base.Awake();
			m_InitialScale = m_AnimTransform.localScale;
		}

		protected override void HandleAnimation(float ratio)
		{
			m_AnimTransform.localScale = Vector3.Lerp(m_InitialScale, m_InitialScale + m_ScaleOffset, m_AnimCurve.Evaluate(ratio));
		}
	}
}
