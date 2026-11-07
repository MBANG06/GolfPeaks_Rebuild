using System;
using LSTools;
using System.Collections.Generic;using UnityEngine;
public class PlayVictoryState : AGameState
{
	public readonly AEvent OnNextLevelRequested;

	public readonly AEvent<LevelData> OnLevelRequested;

	public readonly AEvent OnLevelSelectRequested;

	public readonly AEvent OnNextWorldRequested;

	public readonly AEvent OnCreditsRequested;

	private LevelManager m_LevelMgr;

	private GameUIManager m_UI;

	private UIVictoryPanel m_Panel;

	private LevelData m_CurrentLevel;

	private LevelData m_NextLevelData;

	private bool m_StartedCameraOutro;

	private bool m_FinishedTimer;

	private readonly AEventBinder m_PanelBinder;

	private float m_Timer;

	private const float CONFETTI_DURATION = 1f;

	private const float CAMERA_DURATION = 1.4f;

	public PlayVictoryState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleUpdate()
	{
	}

	protected override void HandleLeave(AState nextState)
	{
		m_PanelBinder.Unbind();
		m_Binder.Unbind();
	}

	private void StartWorldEndAnimation()
	{
	}

	private void FinishLevel()
	{
		if (CheckNextLevel())
		{
			OnNextLevelRequested.Invoke();
			return;
		}
		LevelData currentLevel = m_CurrentLevel;
		if (~(currentLevel.SkipWorldCompleteScreen ? 1u : 0u) == 0)
		{
			HandleLevelSelectRequested();
		}
		else
		{
			ShowVictoryPanel();
		}
	}

	private void CheckAchievements()
	{
	}

	private bool CheckNextLevel()
	{
		return false;
	}

	private bool IsBaseSetLevel(LevelData data)
	{
		return false;
	}

	private void ShowVictoryPanel()
	{
	}

	private void HideVictoryPanel(Action<AUIBehaviour> callback)
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}

	private void HandleLevelFadeFinished(AUIBehaviour panel)
	{
		((AEvent<object>)(object)OnLevelRequested).Invoke((object)m_NextLevelData);
	}

	private void HandleLevelSelectRequested()
	{
	}

	private void HandleLevelSelectFadeFinished(AUIBehaviour panel)
	{
		OnLevelSelectRequested.Invoke();
	}

	private void HandleNextWorldRequested()
	{
	}

	private void HandleNextWorldFadeFinished(AUIBehaviour panel)
	{
		OnNextWorldRequested.Invoke();
	}

	private void HandleCreditsRequested()
	{
	}

	private void HandleCreditsFadeFinished(AUIBehaviour panel)
	{
		OnCreditsRequested.Invoke();
	}
}
