using System;
using System.Collections;
using LSTools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITopPanel : AUIPanel
{
	public readonly AEvent OnBackClicked;

	public readonly AEvent OnUndoClicked;

	public readonly AEvent OnRestartClicked;

	public readonly AEvent OnHintClicked;

	public readonly AEvent OnSkipClicked;

	[SerializeField]
	private UIGameInputView m_BackInput;

	[SerializeField]
	private UIGameInputView m_UndoInput;

	[SerializeField]
	private UIGameInputView m_RestartInput;

	[SerializeField]
	private UIGameBoosterInputView m_HintInput;

	[SerializeField]
	private UIGameBoosterInputView m_SkipInput;

	[SerializeField]
	private UIButton m_DEBUG_EnableButton;

	[SerializeField]
	[Space]
	private GameObject m_LevelInfoDir;

	[SerializeField]
	private TMP_Text m_LevelInfoValue;

	[SerializeField]
	private Image m_LevelCompleteImage;

	[SerializeField]
	private LocalizedTMP_Text m_HintFeedbackLabel;

	private LevelManager m_LevelMgr;

	private Coroutine m_FeedbackCoroutine;

	private Coroutine m_PulseActionCoroutine;

	private RectTransform m_PulseTarget;

	private const int IPHONEX_TOP_OFFSET = -70;

	private int m_DEBUG_EnableClickCounter;

	private const int DEBUG_ENABLECLICKTHRESHOLD = 10;

	private const float FEEDBACK_DURATION = 2.0f;

	protected override void Awake()
	{
		base.Awake();
		m_DEBUG_EnableClickCounter = 0;
		if (m_HintFeedbackLabel != null)
		{
			m_HintFeedbackLabel.gameObject.SetActive(false);
		}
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
		if (m_HintInput != null)
		{
			m_HintInput.Initialize();
			InitializeButton(m_HintInput.Button, HandleHintClicked);
		}
		if (m_SkipInput != null)
		{
			m_SkipInput.Initialize();
			InitializeButton(m_SkipInput.Button, HandleSkipClicked);
		}
		if (m_DEBUG_EnableButton != null)
		{
			m_Binder.Bind(m_DEBUG_EnableButton.OnClicked, DEBUG_HandleEnableClicked);
		}
		m_LevelMgr = GolfManager.Instance.Game.LevelMgr;
		m_Binder.Bind(m_LevelMgr.OnLevelLoaded, HandleLevelLoaded);
		m_Binder.Bind(m_LevelMgr.OnUndoStackUpdated, HandleUndoStackUpdated);
		if (GolfManager.Instance.Boosters != null)
		{
			m_Binder.Bind(GolfManager.Instance.Boosters.OnBoosterCountChanged, HandleBoosterCountChanged);
		}
		HandleUndoStackUpdated();
		RefreshBoosterCounts();
	}

	private void InitializeButton(UIButton button, Action callback)
	{
		if (button == null)
		{
			return;
		}
		m_Binder.Bind(button.OnEnter, HandleButtonSelected);
		m_Binder.Bind(button.OnSelected, HandleButtonSelected);
		m_Binder.Bind(button.OnClicked, callback);
	}

	public void SetUndoButtonActive(bool set)
	{
		if (m_UndoInput != null)
		{
			m_UndoInput.SetInteractable(set);
		}
	}

	public void SetBoosterButtonsState(bool allowInteraction, bool hintAlreadyActive, bool isLevelAlreadyCompleted)
	{
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;
		int hintCount = boosters != null ? boosters.GetCount(EBoosterType.Hint) : 0;
		int skipCount = boosters != null ? boosters.GetCount(EBoosterType.SkipLevel) : 0;

		if (m_HintInput != null)
		{
			m_HintInput.SetCount(hintCount);
			m_HintInput.SetInteractable(allowInteraction && !hintAlreadyActive && hintCount > 0);
		}
		if (m_SkipInput != null)
		{
			m_SkipInput.SetCount(skipCount);
			m_SkipInput.SetInteractable(allowInteraction && !isLevelAlreadyCompleted && skipCount > 0);
		}
	}

	public void RefreshBoosterCounts()
	{
		BoosterManager boosters = GolfManager.Instance != null ? GolfManager.Instance.Boosters : null;
		if (boosters == null)
		{
			return;
		}
		if (m_HintInput != null)
		{
			m_HintInput.SetCount(boosters.GetCount(EBoosterType.Hint));
		}
		if (m_SkipInput != null)
		{
			m_SkipInput.SetCount(boosters.GetCount(EBoosterType.SkipLevel));
		}
	}

	public void ShowHintDeadEndFeedback(bool canUndo)
	{
		if (m_HintFeedbackLabel != null && gameObject.activeInHierarchy)
		{
			if (m_FeedbackCoroutine != null)
			{
				StopCoroutine(m_FeedbackCoroutine);
			}
			m_FeedbackCoroutine = StartCoroutine(Cor_ShowHintFeedback());
		}

		UIGameInputView pulseTarget = (canUndo && m_UndoInput != null) ? m_UndoInput : m_RestartInput;
		if (pulseTarget != null && gameObject.activeInHierarchy)
		{
			if (m_PulseActionCoroutine != null)
			{
				StopCoroutine(m_PulseActionCoroutine);
				m_PulseActionCoroutine = null;
			}
			if (m_PulseTarget != null)
			{
				m_PulseTarget.localScale = Vector3.one;
			}
			m_PulseTarget = pulseTarget.RectTransform;
			m_PulseActionCoroutine = StartCoroutine(Cor_PulseTarget(m_PulseTarget));
		}
	}

	public void HideHintFeedback()
	{
		if (m_FeedbackCoroutine != null)
		{
			StopCoroutine(m_FeedbackCoroutine);
			m_FeedbackCoroutine = null;
		}
		if (m_PulseActionCoroutine != null)
		{
			StopCoroutine(m_PulseActionCoroutine);
			m_PulseActionCoroutine = null;
		}
		if (m_PulseTarget != null)
		{
			m_PulseTarget.localScale = Vector3.one;
			m_PulseTarget = null;
		}
		if (m_HintFeedbackLabel != null)
		{
			m_HintFeedbackLabel.gameObject.SetActive(false);
		}
	}

	private void OnDisable()
	{
		HideHintFeedback();
	}

	private IEnumerator Cor_ShowHintFeedback()
	{
		m_HintFeedbackLabel.gameObject.SetActive(true);
		m_HintFeedbackLabel.SetKey("game_booster_hint_deadend");
		yield return new WaitForSeconds(FEEDBACK_DURATION);
		m_HintFeedbackLabel.gameObject.SetActive(false);
		m_FeedbackCoroutine = null;
	}

	private IEnumerator Cor_PulseTarget(RectTransform target)
	{
		if (target == null)
		{
			yield break;
		}
		float timer = 0f;
		const float duration = 0.45f;
		while (timer < duration)
		{
			float s = 1f + 0.22f * Mathf.Sin(timer / duration * Mathf.PI);
			target.localScale = new Vector3(s, s, 1f);
			timer += Time.deltaTime;
			yield return null;
		}
		target.localScale = Vector3.one;
		m_PulseActionCoroutine = null;
		m_PulseTarget = null;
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

	private void HandleHintClicked()
	{
		OnHintClicked.Invoke();
	}

	private void HandleSkipClicked()
	{
		OnSkipClicked.Invoke();
	}

	private void HandleBoosterCountChanged(EBoosterType type, int count)
	{
		RefreshBoosterCounts();
	}

	private void HandleLevelLoaded(Level level)
	{
		m_UndoInput.SetInteractable(set: false);
		HideHintFeedback();
		SetLevelInfo(level);
		WorldPaletteData palette = level.Data.GetPalette();
		if (palette != null)
		{
			m_BackInput.SetPalette(palette);
			m_UndoInput.SetPalette(palette);
			m_RestartInput.SetPalette(palette);
			if (m_HintInput != null)
			{
				m_HintInput.SetPalette(palette);
			}
			if (m_SkipInput != null)
			{
				m_SkipInput.SetPalette(palette);
			}
			if (m_HintFeedbackLabel != null)
			{
				TMP_Text txt = m_HintFeedbackLabel.GetComponent<TMP_Text>();
				if (txt != null)
				{
					txt.color = palette.LevelTextColor;
				}
			}
			m_LevelInfoValue.color = palette.LevelTextColor;
			m_LevelCompleteImage.color = palette.LevelTextColor;
		}
		RefreshBoosterCounts();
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
		OnHintClicked = new AEvent();
		OnSkipClicked = new AEvent();
	}
}
