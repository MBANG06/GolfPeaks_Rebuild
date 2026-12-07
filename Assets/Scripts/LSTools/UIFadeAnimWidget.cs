using UnityEngine;

namespace LSTools
{
	public class UIFadeAnimWidget : AUIAnimWidget
	{
		[SerializeField]
		[Space]
		protected CanvasGroup m_AnimGroup;

		[SerializeField]
		private AnimationCurve m_AlphaCurve= AnimationCurve.Linear(0f, 1f, 1f, 1f);

		protected override void HandleShow()
		{
			float time = Time.time;
			m_AnimationStartTime = time;
			m_AnimGroup.alpha = 0f;
		}

		protected override void HandleAnimation(float ratio)
		{
			float alpha = m_AlphaCurve.Evaluate(ratio);
			m_AnimGroup.alpha = alpha;
		}
	}
}
