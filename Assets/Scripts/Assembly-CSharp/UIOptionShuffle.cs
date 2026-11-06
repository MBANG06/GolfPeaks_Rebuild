using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIOptionShuffle : Selectable
{
	public readonly AEvent<UIOptionShuffle> OnEnter;

	public readonly AEvent<UIOptionShuffle> OnSelected;

	[SerializeField]
	private LocalizedTMP_Text m_Label;

	[Header("Left Button")]
	[SerializeField]
	private UIButton m_LeftShuffleButton;

	[SerializeField]
	private Animator m_LeftButtonAnimator;

	protected bool m_IsLeftButtonActive;

	[Header("Right Button")]
	[SerializeField]
	private UIButton m_RightShuffleButton;

	[SerializeField]
	private Animator m_RightButtonAnimator;

	protected bool m_IsRightButtonActive;

	[Header("Inner Value")]
	[SerializeField]
	private TMP_Text m_ValueLabel;

	[SerializeField]
	private LocalizedTMP_Text m_ValueLocText;

	[SerializeField]
	private Animator m_ContentsAnimator;

	public AEvent<int> OnShuffleButtonClicked;

	private readonly AEventBinder m_Binder;

	public bool IsLeftButtonActive => false;

	public bool IsRightButtonActive => false;

	public override void OnPointerEnter(PointerEventData eventData)
	{
	}

	public override void OnSelect(BaseEventData eventData)
	{
	}

	public override void OnDeselect(BaseEventData eventData)
	{
	}

	public void Initialize(string text, string labelKey, bool key = false)
	{
	}

	protected void DeactivateButton(UIButton button)
	{
	}

	protected void ActivateButton(UIButton button)
	{
	}

	public void Uninitialize()
	{
	}

	private void Update()
	{
	}

	private void HandleLeftButtonClicked()
	{
	}

	private void HandleRightButtonClicked()
	{
	}

	private bool HandleButtonClicked(int value)
	{
		return false;
	}

	private void HandleLeftButtonDown()
	{
	}

	private void HandleRightButtonDown()
	{
	}

	private void HandleLeftButtonUp()
	{
	}

	private void HandleLeftButtonPointerExit()
	{
	}

	private void HandleRightButtonUp()
	{
	}

	private void HandleRightButtonPointerExit()
	{
	}

	private void LeftButtonUp()
	{
	}

	private void RightButtonUp()
	{
	}

	public void SetValueText(string text)
	{
	}

	public void SetValueKey(string key)
	{
	}

	public void DeactivateLeftButton()
	{
	}

	public void ActivateLeftButton()
	{
	}

	public void DeactivateRightButton()
	{
	}

	public void ActivateRightButton()
	{
	}
}
