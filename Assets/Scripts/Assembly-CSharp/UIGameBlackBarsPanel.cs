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

	protected override bool m_InitializeVisible => false;

	protected override void Awake()
	{
	}

	protected override void HandleShow()
	{
	}

	protected override void HandleHide()
	{
	}

	protected override void Update()
	{
	}

	private void UpdateBarsVisibility()
	{
	}

	private void ForceBarsVisibility(bool set)
	{
	}

	private void SetBarVisibility()
	{
	}
}
