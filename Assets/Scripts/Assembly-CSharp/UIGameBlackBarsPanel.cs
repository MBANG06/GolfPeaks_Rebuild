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

	protected override bool m_InitializeVisible
	{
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
		if (m_CurrentBarVisiblity != m_TargetBarVisibility)
		{
			float num = ((m_TargetBarVisibility - m_CurrentBarVisiblity < 0f) ? (-1f) : 1f);
			m_CurrentBarVisiblity += num * (BAR_SPEED * Time.deltaTime);
			float num2 = ((m_TargetBarVisibility - m_CurrentBarVisiblity < 0f) ? (-1f) : 1f);
			if (num != num2)
			{
				m_CurrentBarVisiblity = m_TargetBarVisibility;
			}
			SetBarVisibility();
		}
	}

	private void ForceBarsVisibility(bool set)
	{
		float num = (set ? 1f : 0f);
		m_CurrentBarVisiblity = num;
		m_TargetBarVisibility = num;
		SetBarVisibility();
	}

	private void SetBarVisibility()
	{
		Vector3 localScale = new Vector3(1f, m_CurrentBarVisiblity, 1f);
		m_TopBar.localScale = localScale;
		m_BottomBar.localScale = localScale;
	}
}
