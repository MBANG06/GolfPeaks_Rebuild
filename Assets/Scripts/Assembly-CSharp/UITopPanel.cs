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
	}

	private void InitializeButton(UIButton button, Action callback)
	{
	}

	public void SetUndoButtonActive(bool set)
	{
		m_UndoInput.SetInteractable(set);
	}

	public void SetLevelInfo(Level level)
	{
	}

	private void FixIPXOffset()
	{
	}

	private void HandleButtonSelected(UIButton button)
	{
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX((ESFXType)touchCount);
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
	}

	private void HandleUndoStackUpdated()
	{
	}

	private void DEBUG_HandleEnableClicked()
	{
	}
}
