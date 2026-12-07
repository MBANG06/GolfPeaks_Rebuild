using System;
using LSTools;
using Rewired;
using UnityEngine;

public class CreditsUIManager : AUIManager
{
	public readonly AEvent OnBackRequested;

	public readonly AEvent<LevelData> OnCreditsLevelTransitionFinished;

	[SerializeField]
	private UIMenuCreditsPanel m_CreditsPanel;

	[SerializeField]
	private CanvasGroup m_HorizontalGroup;

	[SerializeField]
	private RectTransform m_HorizontalDir;

	[SerializeField]
	protected UIGolfButton m_HorizontalBackButton;

	[SerializeField]
	private CanvasGroup m_VerticalGroup;

	[SerializeField]
	private RectTransform m_VerticalDir;

	[SerializeField]
	protected UIGolfButton m_VerticalBackButton;

	[SerializeField]
	private UITransitionPanel m_TransitionPanel;

	[NonSerialized]
	private LevelData m_TargetLevel;

	public static readonly Color TRANSITION_COLOR;

	public UITransitionPanel TransitionPanel 	{
		get
		{
			return m_TransitionPanel;
		}
	}

	public float SCROLL_OFFSET { get; private set; }

	protected override void HandleInitialization()
	{
		base.HandleInitialization();
		AddPanel(m_CreditsPanel);
		AddPanel(m_TransitionPanel);
		PreparePanel();
		m_TransitionPanel.Show();
		m_TransitionPanel.StartTransition(new Vector3((float)Screen.width, (float)Screen.height, 0f), TRANSITION_COLOR, show: false);
	}

	private void Update()
	{
		UpdateInput();
	}

	private void PreparePanel()
	{
		bool isHorizontal = GolfManager.Instance.IsHorizontal;
		m_HorizontalGroup.gameObject.SetActive(isHorizontal);
		m_HorizontalGroup.alpha = (isHorizontal ? 1f : 0f);
		if (m_HorizontalBackButton != null)
		{
			m_Binder.Bind(m_HorizontalBackButton.OnEnter, HandleBackSelected);
			m_Binder.Bind(m_HorizontalBackButton.OnSelected, HandleBackSelected);
			m_Binder.Bind(m_HorizontalBackButton.OnClicked, HandleBackRequested);
		}
		m_VerticalGroup.gameObject.SetActive(!isHorizontal);
		m_VerticalGroup.alpha = (isHorizontal ? 0f : 1f);
		if (m_VerticalBackButton != null)
		{
			m_Binder.Bind(m_VerticalBackButton.OnEnter, HandleBackSelected);
			m_Binder.Bind(m_VerticalBackButton.OnSelected, HandleBackSelected);
			m_Binder.Bind(m_VerticalBackButton.OnClicked, HandleBackRequested);
		}
		if (m_CreditsPanel != null)
		{
			m_CreditsPanel.gameObject.SetActive(value: true);
			m_CreditsPanel.transform.SetParent(isHorizontal ? m_HorizontalDir : m_VerticalDir);
			m_Binder.Bind(m_CreditsPanel.OnLevelRequested, HandleCreditsLevelRequested);
			m_CreditsPanel.Initialize();
			m_CreditsPanel.Hide(force: true);
			m_CreditsPanel.Show();
			m_CreditsPanel.ResizeAfterReparenting();
		}
	}

	private void StartTransition(Action onFinished, Color transitionCol)
	{
		m_Binder.Unbind();
		if (GolfManager.Instance.Audio != null)
		{
			GolfManager.Instance.Audio.FadeOutMusic();
		}
		m_Binder.Bind(m_TransitionPanel.OnFinished, onFinished);
		m_TransitionPanel.StartTransition(new Vector3((float)Screen.width, (float)Screen.height, 0f), transitionCol, show: true);
	}

	private void UpdateInput()
	{
		ControllerType lastActiveControllerType = InputManager.GetLastActiveControllerType();
		if (lastActiveControllerType != ControllerType.Custom)
		{
			Player rewiredPlayer = InputManager.GetRewiredPlayer();
			UpdateBackInput(rewiredPlayer);
			UpdateScrollInput(rewiredPlayer);
		}
	}

	private void UpdateScrollInput(Player player)
	{
		if (player == null || m_CreditsPanel == null)
		{
			return;
		}
		float num = 0f - player.GetAxis("act_LStickVer");
		num -= player.GetAxis("act_UIVer");
		if (InputManager.GetLastActiveControllerType() != ControllerType.Custom && Input.mouseScrollDelta.y == 0f)
		{
			num += player.GetAxis("mouse_Scroll") * -50f;
		}
		m_CreditsPanel.UpdateScrollSpeed(num);
	}

	private void UpdateBackInput(Player player)
	{
		if (m_TransitionPanel.IsTransitioning || player == null)
		{
			return;
		}
		if (player.GetButtonDown("act_B") || player.GetButtonDown("act_Start"))
		{
			HandleBackRequested();
		}
	}

	private void HandleCreditsLevelRequested(LevelData level)
	{
		if (m_TransitionPanel == null || m_TransitionPanel.IsTransitioning)
		{
			return;
		}
		if (level != null)
		{
			m_TargetLevel = level;
			Color transitionCol = TRANSITION_COLOR;
			WorldPaletteData palette = level.GetPalette();
			if (palette != null)
			{
				transitionCol = palette.BackgroundColor;
			}
			StartTransition(HandleCreditsLevelTransitionFinished, transitionCol);
		}
	}

	private void HandleCreditsLevelTransitionFinished()
	{
		OnCreditsLevelTransitionFinished.Invoke(m_TargetLevel);
	}

	private void HandleBackSelected(UIButton button)
	{
		if (InputManager.GetTouchCount() == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleBackRequested()
	{
		if (m_TransitionPanel == null || m_TransitionPanel.IsTransitioning)
		{
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		StartTransition(HandleMenuTransitionFinished, TRANSITION_COLOR);
	}

	private void HandleMenuTransitionFinished()
	{
		OnBackRequested.Invoke();
	}

	public CreditsUIManager()
	{
		OnBackRequested = new AEvent();
		OnCreditsLevelTransitionFinished = new AEvent<LevelData>();
	}

	static CreditsUIManager()
	{
		TRANSITION_COLOR = new Color(0.827451f, 0.972549f, 1f, 1f);
	}
}
