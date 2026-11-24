using System;
using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class UITopPanel : AUIPanel
{
	public readonly AEvent OnBackClicked;

	public readonly AEvent OnUndoClicked;

	public readonly AEvent OnRestartClicked;

	[SerializeField]
	private UIGameInputView m_BackInput;

	[SerializeField]
	private UIGameInputView m_UndoInput;

	[SerializeField]
	private UIGameInputView m_RestartInput;

	[SerializeField]
	private UIButton m_DEBUG_EnableButton;

	[SerializeField]
	[Space]
	private GameObject m_LevelInfoDir;

	[SerializeField]
	private TMP_Text m_LevelInfoValue;

	[SerializeField]
	private Image m_LevelCompleteImage;

	private LevelManager m_LevelMgr;

	private const int IPHONEX_TOP_OFFSET = -70;

	private int m_DEBUG_EnableClickCounter;

	private const int DEBUG_ENABLECLICKTHRESHOLD = 10;

	protected override void Awake()
	{
		base.Awake();
		m_DEBUG_EnableClickCounter = 0;
	}

	public override void Initialize()
	{
		base.Initialize();
		if (m_BackInput != null)
		{
			m_BackInput.Initialize();
			InitializeButton(m_BackInput.Button, HandleBackClicked);
		}
		if (m_UndoInput != null)
		{
			m_UndoInput.Initialize();
			InitializeButton(m_UndoInput.Button, HandleUndoClicked);
		}
		if (m_RestartInput != null)
		{
			m_RestartInput.Initialize();
			InitializeButton(m_RestartInput.Button, HandleRestartClicked);
		}
		m_Binder.Bind(m_DEBUG_EnableButton.OnClicked, DEBUG_HandleEnableClicked);
		m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		m_Binder.Bind(m_LevelMgr.OnLevelLoaded, HandleLevelLoaded);
		m_Binder.Bind(m_LevelMgr.OnUndoStackUpdated, HandleUndoStackUpdated);
		HandleUndoStackUpdated();
	}

	private void InitializeButton(UIButton button, Action callback)
	{
		m_Binder.Bind(button.OnEnter, HandleButtonSelected);
		m_Binder.Bind(button.OnSelected, HandleButtonSelected);
		m_Binder.Bind(button.OnClicked, callback);
	}

	public void SetUndoButtonActive(bool set)
	{
		m_UndoInput.SetInteractable(set);
	}

	public void SetLevelInfo(Level level)
	{
		string displayName = level.Data.GetDisplayName();
		m_LevelInfoValue.text = displayName;
		m_LevelInfoDir.SetActive(displayName != string.Empty);
		m_LevelCompleteImage.gameObject.SetActive(GolfManager.Instance.Save.IsLevelCompleted(level.Data));
	}

	private void FixIPXOffset()
	{
		Vector2 anchoredPosition = RectTransform.anchoredPosition;
		RectTransform.anchoredPosition = new Vector2(anchoredPosition.x, anchoredPosition.y + (float)IPHONEX_TOP_OFFSET);
	}

	private void HandleButtonSelected(UIButton button)
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleBackClicked()
	{
		OnBackClicked.Invoke();
	}

	private void HandleUndoClicked()
	{
		OnUndoClicked.Invoke();
	}

	private void HandleRestartClicked()
	{
		OnRestartClicked.Invoke();
	}

	private void HandleLevelLoaded(Level level)
	{
		m_UndoInput.SetInteractable(set: false);
		SetLevelInfo(level);
		WorldPaletteData palette = level.Data.GetPalette();
		if (palette != null)
		{
			m_BackInput.SetPalette(palette);
			m_UndoInput.SetPalette(palette);
			m_RestartInput.SetPalette(palette);
			m_LevelInfoValue.color = palette.LevelTextColor;
			m_LevelCompleteImage.color = palette.LevelTextColor;
		}
	}

	private void HandleUndoStackUpdated()
	{
		m_UndoInput.SetInteractable(m_LevelMgr.CurrentUndoStack != null && m_LevelMgr.CurrentUndoStack.Count > 0);
	}

	private void DEBUG_HandleEnableClicked()
	{
		if (m_LevelCompleteImage.gameObject.activeSelf && ++m_DEBUG_EnableClickCounter >= DEBUG_ENABLECLICKTHRESHOLD + 1)
		{
			GolfManager.Instance.DEBUG_SetActive();
		}
	}

	public UITopPanel()
	{
		OnBackClicked = new AEvent();
		OnUndoClicked = new AEvent();
		OnRestartClicked = new AEvent();
	}
}
