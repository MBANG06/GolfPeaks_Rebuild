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
	}

	private void Update()
	{
		UpdateInput();
	}

	private void PreparePanel()
	{
	}

	private void StartTransition(Action onFinished, Color transitionCol)
	{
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
	}

	private void UpdateBackInput(Player player)
	{
	}

	private void HandleCreditsLevelRequested(LevelData level)
	{
	}

	private void HandleCreditsLevelTransitionFinished()
	{
		((AEvent<object>)(object)OnCreditsLevelTransitionFinished).Invoke((object)m_TargetLevel);
	}

	private void HandleBackSelected(UIButton button)
	{
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX((ESFXType)touchCount);
		}
	}

	private void HandleBackRequested()
	{
	}

	private void HandleMenuTransitionFinished()
	{
		OnBackRequested.Invoke();
	}
}
