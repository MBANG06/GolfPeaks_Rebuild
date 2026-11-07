using LSTools;
using UnityEngine;

public class UIMoveAnimWidget_Golf : AUIAnimWidget
{
	[Space]
	[SerializeField]
	protected RectTransform m_AnimTransform;

	[SerializeField]
	private AnimationCurve m_MovementCurve= AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[SerializeField]
	[Header("Horizontal")]
	private Vector2 m_HorizontalStartPos;

	[SerializeField]
	private Vector2 m_HorizontalEndPos;

	[SerializeField]
	[Header("Vertical")]
	private Vector2 m_VerticalStartPos;

	[SerializeField]
	private Vector2 m_VerticalEndPos;

	protected override void HandleAnimation(float ratio)
	{
	}
}
