using UnityEngine;

namespace LSTools
{
	public class UIMoveAnimWidget : AUIAnimWidget
	{
		[Space]
		[SerializeField]
		protected RectTransform m_AnimTransform;

		[SerializeField]
		private AnimationCurve m_MovementCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		private bool m_UseAbsolute;

		[Conditional("m_UseAbsolute", false, true)]
		[SerializeField]
		private Vector2 m_StartPos = new Vector2(0.7f, 0.4f);

		[Conditional("m_UseAbsolute", false, true)]
		[SerializeField]
		private Vector2 m_EndPos = new Vector2(0.9f, 0.7f);

		[SerializeField]
		[Conditional("m_UseAbsolute", true, true)]
		private Vector2 m_StartPosAbs = new Vector2(0f, 0f);

		[SerializeField]
		[Conditional("m_UseAbsolute", true, true)]
		private Vector2 m_EndPosAbs = new Vector2(0f, 100f);

		protected override void HandleAnimation(float ratio)
		{
			float t = m_MovementCurve.Evaluate(ratio);
			if (m_UseAbsolute)
			{
				m_AnimTransform.localPosition = Vector2.Lerp(m_StartPosAbs, m_EndPosAbs, t);
				return;
			}
			Vector2 anchor = Vector2.Lerp(m_StartPos, m_EndPos, t);
			m_AnimTransform.anchorMin = anchor;
			m_AnimTransform.anchorMax = anchor;
			m_AnimTransform.anchoredPosition = Vector2.zero;
		}
	}
}
