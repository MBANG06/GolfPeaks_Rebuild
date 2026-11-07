using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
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

	public bool IsLeftButtonActive 	{
		get
		{
			return m_IsLeftButtonActive;
		}
	}

	public bool IsRightButtonActive 	{
		get
		{
			return m_IsRightButtonActive;
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		((AEvent<object>)(object)OnEnter).Invoke((object)this);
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
		button.SetInteractable(set: false);
	}

	protected void ActivateButton(UIButton button)
	{
		button.SetInteractable(set: true);
	}

	public void Uninitialize()
	{
		m_Binder.Unbind();
	}

	private void Update()
	{
	}

	private void HandleLeftButtonClicked()
	{
		//IL_000f: Expected I4, but got I8
		bool flag = HandleButtonClicked(-1);
	}

	private void HandleRightButtonClicked()
	{
		bool flag = HandleButtonClicked(1);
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
		LeftButtonUp();
	}

	private void HandleLeftButtonPointerExit()
	{
		LeftButtonUp();
	}

	private void HandleRightButtonUp()
	{
		RightButtonUp();
	}

	private void HandleRightButtonPointerExit()
	{
		RightButtonUp();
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
		m_ValueLocText.SetKey(key);
	}

	public void DeactivateLeftButton()
	{
		m_IsLeftButtonActive = false;
		m_LeftButtonAnimator.Rebind();
		m_LeftShuffleButton.SetInteractable(set: false);
	}

	public void ActivateLeftButton()
	{
		m_IsLeftButtonActive = true;
		m_LeftShuffleButton.SetInteractable(set: true);
	}

	public void DeactivateRightButton()
	{
		m_IsRightButtonActive = false;
		m_RightButtonAnimator.Rebind();
		m_RightShuffleButton.SetInteractable(set: false);
	}

	public void ActivateRightButton()
	{
		m_IsRightButtonActive = true;
		m_RightShuffleButton.SetInteractable(set: true);
	}
}
