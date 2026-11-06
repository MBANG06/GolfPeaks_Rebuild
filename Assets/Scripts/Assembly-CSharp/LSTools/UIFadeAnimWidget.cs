using UnityEngine;

namespace LSTools
{
	public class UIFadeAnimWidget : AUIAnimWidget
	{
		[SerializeField]
		[Space]
		protected CanvasGroup m_AnimGroup;

		[SerializeField]
		private AnimationCurve m_AlphaCurve;

		protected override void HandleShow()
		{
		}

		protected override void HandleAnimation(float ratio)
		{
		}
	}
}
