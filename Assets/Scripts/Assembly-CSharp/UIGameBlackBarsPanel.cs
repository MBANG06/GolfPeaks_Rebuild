using LSTools;
using UnityEngine;

public class UIGameBlackBarsPanel : AUIPanel
{
	[SerializeField]
	private RectTransform m_TopBar;

	[SerializeField]
	private RectTransform m_BottomBar;

	private float m_CurrentBarVisiblity;

	private float m_TargetBarVisibility;

	private const float BAR_SPEED = 2f;

	protected override bool m_InitializeVisible 	{
		get
		{
			return false;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_Group.alpha = 1f;
		m_CurrentBarVisiblity = 0f;
		SetBarVisibility();
	}

	protected override void HandleShow()
	{
		m_TargetBarVisibility = 1f;
	}

	protected override void HandleHide()
	{
		m_TargetBarVisibility = 0f;
	}

	protected override void Update()
	{
		base.Update();
		if (IsVisible)
		{
			UpdateBarsVisibility();
		}
	}

	private void UpdateBarsVisibility()
	{
		//IL_003c: Invalid comparison between F4 and I4
		//IL_00fc: Invalid comparison between F4 and I4
		if (m_CurrentBarVisiblity != m_TargetBarVisibility)
		{
			float num = m_TargetBarVisibility - m_CurrentBarVisiblity;
			double num2 = ((num < 0f) ? (-1.0) : 1.0);
			float deltaTime = Time.deltaTime;
			float num3 = deltaTime + deltaTime;
			double num4 = num2 * (double)num3;
			float num5 = m_CurrentBarVisiblity + (float)num4;
			float num6 = m_TargetBarVisibility - num5;
			double num7 = ((num6 < 0f) ? (-1.0) : 1.0);
			bool flag = num2 == num7;
			m_CurrentBarVisiblity = num5;
			if (!flag)
			{
				m_CurrentBarVisiblity = m_TargetBarVisibility;
			}
			SetBarVisibility();
		}
	}

	private void ForceBarsVisibility(bool set)
	{
	}

	private void SetBarVisibility()
	{
	}
}
