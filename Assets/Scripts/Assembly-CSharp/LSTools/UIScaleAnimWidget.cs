using UnityEngine;

namespace LSTools
{
	public class UIScaleAnimWidget : AUIAnimWidget
	{
		[Space]
		[SerializeField]
		protected RectTransform m_AnimTransform;

		[SerializeField]
		private AnimationCurve m_AnimCurve;

		[SerializeField]
		private Vector3 m_ScaleOffset;

		private Vector3 m_InitialScale;

		protected override void Awake()
		{
		}

		protected override void HandleAnimation(float ratio)
		{
		}
	}
}
