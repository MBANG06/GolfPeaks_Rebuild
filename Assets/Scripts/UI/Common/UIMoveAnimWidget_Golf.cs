using LSTools;
using UnityEngine;

public class UIMoveAnimWidget_Golf : AUIAnimWidget
{
	[Space]
	[SerializeField]
	protected RectTransform m_AnimTransform;

	[SerializeField]
	private AnimationCurve m_MovementCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[SerializeField]
	[Header("Horizontal")]
	private Vector2 m_HorizontalStartPos = new Vector2(0.7f, 0.4f);

	[SerializeField]
	private Vector2 m_HorizontalEndPos = new Vector2(0.9f, 0.7f);

	[SerializeField]
	[Header("Vertical")]
	private Vector2 m_VerticalStartPos = new Vector2(0.7f, 0.4f);

	[SerializeField]
	private Vector2 m_VerticalEndPos = new Vector2(0.9f, 0.7f);

	protected override void HandleAnimation(float ratio)
	{
		float t = m_MovementCurve.Evaluate(ratio);
		Vector2 vector = (GolfManager.Instance.IsHorizontal ? Vector2.Lerp(m_HorizontalStartPos, m_HorizontalEndPos, t) : Vector2.Lerp(m_VerticalStartPos, m_VerticalEndPos, t));
		m_AnimTransform.anchorMin = vector;
		m_AnimTransform.anchorMax = vector;
		m_AnimTransform.anchoredPosition = Vector2.zero;
	}
}
