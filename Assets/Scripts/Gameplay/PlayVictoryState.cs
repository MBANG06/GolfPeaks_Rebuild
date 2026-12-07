using System;
using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class PlayVictoryState : AGameState
{
	public readonly AEvent OnNextLevelRequested = new AEvent();

	public readonly AEvent<LevelData> OnLevelRequested = new AEvent<LevelData>();

	public readonly AEvent OnLevelSelectRequested = new AEvent();

	public readonly AEvent OnNextWorldRequested = new AEvent();

	public readonly AEvent OnCreditsRequested = new AEvent();

	private LevelManager m_LevelMgr;

	private GameUIManager m_UI;

	private UIVictoryPanel m_Panel;

	private LevelData m_CurrentLevel;

	private LevelData m_NextLevelData;

	private bool m_StartedCameraOutro;

	private bool m_FinishedTimer;

	private bool m_IsTransitioning;

	private readonly AEventBinder m_PanelBinder = new AEventBinder();

	private float m_Timer;

	private const float CONFETTI_DURATION = 1f;

	private const float CAMERA_DURATION = 1.4f;

	public PlayVictoryState()
		: base(EGameStateID.PlayVictoryState)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
		m_NextLevelData = null;
		m_IsTransitioning = false;
		GolfManager instance = GolfManager.Instance;
		if (instance != null && instance.Game != null)
		{
			m_LevelMgr = instance.Game.LevelMgr;
			if (m_LevelMgr != null && m_LevelMgr.CurrentLevel != null)
			{
				m_CurrentLevel = m_LevelMgr.CurrentLevel.Data;
				if (instance.Save != null)
				{
					int undoCount = (m_LevelMgr.CurrentUndoStack != null) ? m_LevelMgr.CurrentUndoStack.Count : 0;
					instance.Save.SetLevelCompleted(m_CurrentLevel, undoCount);
				}
			}
			CheckAchievements();
			if (instance.Platform != null && instance.Platform.CloudSaveManager != null)
			{
				instance.Platform.CloudSaveManager.UploadSave();
			}
			m_UI = instance.Game.UI;
			if (m_UI != null)
			{
				m_Panel = m_UI.VictoryPanel;
				if (m_UI.TutorialPanel != null)
				{
					m_UI.TutorialPanel.DespawnCurrentWindow();
				}
			}
			if (m_LevelMgr != null)
			{
				m_LevelMgr.ClearCards(force: false);
			}
		}
		m_StartedCameraOutro = false;
		m_FinishedTimer = false;
		m_Timer = 0f;
	}

	protected override void HandleUpdate()
	{
		base.HandleUpdate();
		if (!m_StartedCameraOutro && m_Timer >= CONFETTI_DURATION)
		{
			m_StartedCameraOutro = true;
			if (!CheckNextLevel())
			{
				StartWorldEndAnimation();
			}
			if (GolfManager.Instance != null && GolfManager.Instance.Game != null && GolfManager.Instance.Game.Camera != null)
			{
				bool reduceMotion = GolfManager.Instance.Options != null && GolfManager.Instance.Options.IsReduceMotionOn;
				GolfManager.Instance.Game.Camera.SetCameraOutro(reduceMotion);
			}
		}
		if (!m_FinishedTimer && m_Timer >= CONFETTI_DURATION + CAMERA_DURATION)
		{
			m_FinishedTimer = true;
			FinishLevel();
		}
		if (m_FinishedTimer && !m_IsTransitioning && Input.GetKeyDown(KeyCode.Escape) && !CheckNextLevel())
		{
			HandleLevelSelectRequested();
		}
		m_Timer += Time.deltaTime;
	}

	protected override void HandleLeave(AState nextState)
	{
		m_PanelBinder.Unbind();
		m_Binder.Unbind();
	}

	private void StartWorldEndAnimation()
	{
		if (m_UI != null)
		{
			if (m_UI.TopPanel != null)
			{
				m_UI.TopPanel.Hide();
			}
			if (m_UI.HandPanel != null)
			{
				m_UI.HandPanel.Hide();
			}
		}
		if (GolfManager.Instance != null && GolfManager.Instance.Game != null && GolfManager.Instance.Game.Camera != null)
		{
			GolfManager.Instance.Game.Camera.StopWorldEndConfetti();
			GolfManager.Instance.Game.Camera.PlayWorldEndConfetti();
		}
	}

	private void FinishLevel()
	{
		if (CheckNextLevel())
		{
			OnNextLevelRequested.Invoke();
			return;
		}
		if (m_CurrentLevel != null && m_CurrentLevel.SkipWorldCompleteScreen)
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
		AchievementManager achievements = (GolfManager.Instance != null) ? GolfManager.Instance.Achievements : null;
		if (achievements == null || m_CurrentLevel == null)
		{
			return;
		}
		if (m_CurrentLevel.ParentWorld != null)
		{
			achievements.CheckWorldBaseCompletionAchievement(m_CurrentLevel.ParentWorld);
			if (m_CurrentLevel.ParentWorld.BonusLevels.Contains(m_CurrentLevel))
			{
				achievements.CheckBonusLevelCompletionAchievements(m_LevelMgr.LevelSelectData);
			}
		}
		if (m_CurrentLevel.UnlockAchievementAfterCompletion)
		{
			achievements.UnlockAchievement(m_CurrentLevel.UnlockAchievementName);
		}
	}

	private bool CheckNextLevel()
	{
		if (m_CurrentLevel == null || m_CurrentLevel.ParentWorld == null)
		{
			return false;
		}
		if (m_CurrentLevel.ParentWorld.BaseLevels.Contains(m_CurrentLevel) && m_LevelMgr.GetNextBaseLevel() != null)
		{
			return true;
		}
		if (m_CurrentLevel.ParentWorld.BonusLevels.Contains(m_CurrentLevel))
		{
			return m_LevelMgr.GetNextLevel() != null;
		}
		return false;
	}

	private bool IsBaseSetLevel(LevelData data)
	{
		if (data == null || data.ParentWorld == null)
		{
			return false;
		}
		return data.ParentWorld.BaseLevels.Contains(data);
	}

	private void ShowVictoryPanel()
	{
		if (m_Panel == null)
		{
			return;
		}
		m_Panel.ResetElementVisibility();
		if (m_CurrentLevel != null && IsBaseSetLevel(m_CurrentLevel) && m_CurrentLevel.ParentWorld != null)
		{
			m_Panel.EnableSecondaryButtonGroup(m_CurrentLevel.ParentWorld.BonusLevels);
		}
		else
		{
			m_Panel.DisableSecondaryButtonGroup();
		}
		m_PanelBinder.Bind(m_Panel.OnLevelRequested, HandleLevelRequested);
		m_PanelBinder.Bind(m_Panel.OnLevelSelectRequested, HandleLevelSelectRequested);
		m_PanelBinder.Bind(m_Panel.OnNextWorldRequested, HandleNextWorldRequested);
		m_PanelBinder.Bind(m_Panel.OnCreditsRequested, HandleCreditsRequested);
		if (m_CurrentLevel.ParentWorld != null)
		{
			m_Panel.UpdateMainButtonVisibility(m_LevelMgr.GetNextWorld(m_CurrentLevel.ParentWorld) != null);
		}
		m_Panel.Show();
		AudioManager audio = GolfManager.Instance.Audio;
		if (audio != null && audio.MusicPlayer != null)
		{
			audio.MusicPlayer.FadeOut();
		}
	}

	private void HideVictoryPanel(Action<AUIBehaviour> callback)
	{
		m_PanelBinder.Unbind();
		if (GolfManager.Instance != null && GolfManager.Instance.Game != null && GolfManager.Instance.Game.Camera != null)
		{
			GolfManager.Instance.Game.Camera.PauseWorldEndConfetti();
		}
		if (m_Panel == null)
		{
			callback(null);
			return;
		}
		m_Panel.Hide();
		if (m_Panel.IsVisible)
		{
			m_PanelBinder.Bind(m_Panel.OnHidden, callback);
		}
		else
		{
			callback(m_Panel);
		}
	}

	private void HandleLevelRequested(LevelData data)
	{
		if (m_IsTransitioning)
		{
			return;
		}
		m_IsTransitioning = true;
		m_NextLevelData = data;
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		HideVictoryPanel(HandleLevelFadeFinished);
	}

	private void HandleLevelFadeFinished(AUIBehaviour panel)
	{
		OnLevelRequested.Invoke(m_NextLevelData);
	}

	private void HandleLevelSelectRequested()
	{
		if (m_IsTransitioning)
		{
			return;
		}
		m_IsTransitioning = true;
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		HideVictoryPanel(HandleLevelSelectFadeFinished);
	}

	private void HandleLevelSelectFadeFinished(AUIBehaviour panel)
	{
		OnLevelSelectRequested.Invoke();
	}

	private void HandleNextWorldRequested()
	{
		if (m_IsTransitioning)
		{
			return;
		}
		m_IsTransitioning = true;
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		HideVictoryPanel(HandleNextWorldFadeFinished);
	}

	private void HandleNextWorldFadeFinished(AUIBehaviour panel)
	{
		OnNextWorldRequested.Invoke();
	}

	private void HandleCreditsRequested()
	{
		if (m_IsTransitioning)
		{
			return;
		}
		m_IsTransitioning = true;
		GolfManager.PlaySFX(ESFXType.LevelButtonClick);
		HideVictoryPanel(HandleCreditsFadeFinished);
	}

	private void HandleCreditsFadeFinished(AUIBehaviour panel)
	{
		OnCreditsRequested.Invoke();
	}
}
