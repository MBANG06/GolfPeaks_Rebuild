using UnityEngine;

namespace LSTools
{
	public class UIMoveAnimWidget : AUIAnimWidget
	{
		[Space]
		[SerializeField]
		protected RectTransform m_AnimTransform;

		[SerializeField]
		private AnimationCurve m_MovementCurve= AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		[SerializeField]
		private bool m_UseAbsolute;

		[Conditional("m_UseAbsolute", false, true)]
		[SerializeField]
		private Vector2 m_StartPos;

		[Conditional("m_UseAbsolute", false, true)]
		[SerializeField]
		private Vector2 m_EndPos;

		[SerializeField]
		[Conditional("m_UseAbsolute", true, true)]
		private Vector2 m_StartPosAbs;

		[SerializeField]
		[Conditional("m_UseAbsolute", true, true)]
		private Vector2 m_EndPosAbs;

		protected override void HandleAnimation(float ratio)
		{
		}
	}
}
