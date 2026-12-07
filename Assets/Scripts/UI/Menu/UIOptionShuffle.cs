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
		OnEnter.Invoke(this);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		OnSelected.Invoke(this);
		m_ContentsAnimator.SetTrigger("Selected");
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		m_ContentsAnimator.SetTrigger("Normal");
	}

	public void Initialize(string text, string labelKey, bool key = false)
	{
		m_Binder.Bind(m_LeftShuffleButton.OnClicked, HandleLeftButtonClicked);
		m_Binder.Bind(m_LeftShuffleButton.OnDown, HandleLeftButtonDown);
		m_Binder.Bind(m_RightShuffleButton.OnClicked, HandleRightButtonClicked);
		m_Binder.Bind(m_RightShuffleButton.OnDown, HandleRightButtonDown);
		if (!string.IsNullOrEmpty(text))
		{
			if (key)
			{
				m_ValueLocText.SetKey(text);
			}
			else
			{
				m_ValueLocText.SetStaticText(text);
			}
		}
		ActivateLeftButton();
		ActivateRightButton();
		if (m_Label != null)
		{
			m_Label.gameObject.SetActive(value: true);
			m_Label.SetText(labelKey, isKey: true);
		}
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
		if (!Application.isPlaying)
		{
			return;
		}
		if (EventSystem.current == null || !(EventSystem.current.currentSelectedGameObject == base.gameObject))
		{
			return;
		}
		if (InputManager.GetUILeftDirInput())
		{
			if (m_IsLeftButtonActive)
			{
				m_LeftButtonAnimator.SetTrigger("Pressed");
			}
			HandleButtonClicked(-1);
		}
		if (InputManager.GetUIRightDirInput())
		{
			if (m_IsRightButtonActive)
			{
				m_RightButtonAnimator.SetTrigger("Pressed");
			}
			HandleButtonClicked(1);
		}
	}

	private void HandleLeftButtonClicked()
	{
		HandleButtonClicked(-1);
	}

	private void HandleRightButtonClicked()
	{
		HandleButtonClicked(1);
	}

	private bool HandleButtonClicked(int value)
	{
		if (value == 1)
		{
			if (!m_IsRightButtonActive)
			{
				GolfManager.PlaySFX(ESFXType.ButtonInvalid);
				return false;
			}
		}
		else if (value != -1 || !m_IsLeftButtonActive)
		{
			GolfManager.PlaySFX(ESFXType.ButtonInvalid);
			return false;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.Selection();
		}
		OnShuffleButtonClicked.Invoke(value);
		return true;
	}

	private void HandleLeftButtonDown()
	{
		if (m_IsLeftButtonActive)
		{
			m_Binder.Bind(m_LeftShuffleButton.OnUp, HandleLeftButtonUp);
			m_Binder.Bind(m_LeftShuffleButton.OnExit, HandleLeftButtonPointerExit);
		}
	}

	private void HandleRightButtonDown()
	{
		if (m_IsRightButtonActive)
		{
			m_Binder.Bind(m_RightShuffleButton.OnUp, HandleRightButtonUp);
			m_Binder.Bind(m_RightShuffleButton.OnExit, HandleRightButtonPointerExit);
		}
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
		m_Binder.Unbind(m_LeftShuffleButton.OnUp, HandleLeftButtonUp);
		m_Binder.Unbind(m_LeftShuffleButton.OnExit, HandleLeftButtonPointerExit);
	}

	private void RightButtonUp()
	{
		m_Binder.Unbind(m_RightShuffleButton.OnUp, HandleRightButtonUp);
		m_Binder.Unbind(m_RightShuffleButton.OnExit, HandleRightButtonPointerExit);
	}

	public void SetValueText(string text)
	{
		m_ValueLabel.SetText(text);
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

	public UIOptionShuffle()
	{
		OnEnter = new AEvent<UIOptionShuffle>();
		OnSelected = new AEvent<UIOptionShuffle>();
		OnShuffleButtonClicked = new AEvent<int>();
		m_Binder = new AEventBinder();
	}
}
