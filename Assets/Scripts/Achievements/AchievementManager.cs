using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class AchievementManager
{
	public readonly AEvent<string> OnAchievementUnlocked = new AEvent<string>();

	public readonly AEvent<string> OnAchievementClaimed = new AEvent<string>();

	public readonly AEvent OnAchievementsUpdated = new AEvent();

	private const string ACH_WORLD_BASE_TEMPLATE = "ach_w{0}end";

	private const string ACH_BONUS = "ach_bonus";

	private const string SAVE_KEY_FORMAT = "ach_state_{0}";

	private const string LEVEL_KEY_FORMAT = "lev_{0}";

	public static readonly Dictionary<string, string> AchievementMap;

	private readonly SaveManager m_Save;

	private readonly BoosterManager m_Boosters;

	private readonly AchievementDatabase m_Database;

	private readonly AEventBinder m_Binder = new AEventBinder();

	private static readonly AchievementData[] EMPTY_LIST = new AchievementData[0];

	public AchievementDatabase Database => m_Database;

	public AchievementManager()
		: this(null, null, null)
	{
	}

	public AchievementManager(SaveManager save, BoosterManager boosters, AchievementDatabase database = null)
	{
		m_Save = save;
		m_Boosters = boosters;
		m_Database = database != null ? database : Resources.Load<AchievementDatabase>(AchievementDatabase.RESOURCES_PATH);
		if (m_Save != null)
		{
			m_Binder.Bind(m_Save.OnSaveLoaded, SyncWithSaveData);
		}
	}

	public void Uninitialize()
	{
		m_Binder.Unbind();
	}

	public void ShowUI()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Menu != null && GolfManager.Instance.Menu.Flow != null)
		{
			GolfManager.Instance.Menu.Flow.ShowAchievementsFromExternal();
			return;
		}
		if (!Application.isEditor && Social.localUser.authenticated)
		{
			Social.ShowAchievementsUI();
		}
	}

	public IReadOnlyList<AchievementData> GetAllAchievements()
	{
		if (m_Database == null || m_Database.Achievements == null)
		{
			return EMPTY_LIST;
		}
		return m_Database.Achievements;
	}

	public EAchievementState GetState(string achId)
	{
		if (m_Save == null || string.IsNullOrEmpty(achId))
		{
			return EAchievementState.Locked;
		}
		int raw = m_Save.Load(GetSaveKey(achId), 0);
		if (raw < 0 || raw > (int)EAchievementState.Claimed)
		{
			return EAchievementState.Locked;
		}
		return (EAchievementState)raw;
	}

	public int GetUnclaimedCount()
	{
		IReadOnlyList<AchievementData> all = GetAllAchievements();
		int count = 0;
		for (int i = 0; i < all.Count; i++)
		{
			AchievementData item = all[i];
			if (item != null && GetState(item.Id) == EAchievementState.UnlockedUnclaimed)
			{
				count++;
			}
		}
		return count;
	}

	public int GetCompletedCount()
	{
		IReadOnlyList<AchievementData> all = GetAllAchievements();
		int count = 0;
		for (int i = 0; i < all.Count; i++)
		{
			AchievementData item = all[i];
			if (item != null && GetState(item.Id) != EAchievementState.Locked)
			{
				count++;
			}
		}
		return count;
	}

	public void GetProgress(AchievementData data, out int current, out int target)
	{
		current = 0;
		target = 1;
		if (data == null)
		{
			return;
		}
		switch (data.ConditionType)
		{
			case EAchievementConditionType.CompleteWorld:
			{
				WorldData worldData = m_Database != null ? m_Database.GetWorldData(data.TargetWorldIndex) : null;
				if (worldData != null)
				{
					List<LevelData> levels = worldData.IsBonusWorld ? worldData.BonusLevels : worldData.BaseLevels;
					CountCompletedLevels(levels, out current, out target);
				}
				break;
			}
			case EAchievementConditionType.CompleteAllBonusLevels:
			{
				LevelSelectData selectData = m_Database != null ? m_Database.LevelSelectData : null;
				if (selectData != null && selectData.Worlds != null)
				{
					target = 0;
					for (int i = 0; i < selectData.Worlds.Count; i++)
					{
						WorldData w = selectData.Worlds[i];
						if (w != null && w.BonusLevels != null)
						{
							CountCompletedLevels(w.BonusLevels, out int c, out int t, clampZeroToOne: false);
							current += c;
							target += t;
						}
					}
					if (target == 0)
					{
						target = 1;
					}
				}
				break;
			}
			case EAchievementConditionType.CompleteSpecificLevel:
			{
				target = 1;
				current = IsSpecificLevelCompleted(data) ? 1 : 0;
				break;
			}
		}
		if (GetState(data.Id) != EAchievementState.Locked)
		{
			current = target;
		}
	}

	public void SyncWithSaveData()
	{
		if (m_Save == null || m_Database == null || m_Database.Achievements == null)
		{
			return;
		}
		bool anyChanged = false;
		for (int i = 0; i < m_Database.Achievements.Count; i++)
		{
			AchievementData data = m_Database.Achievements[i];
			if (data == null || GetState(data.Id) != EAchievementState.Locked)
			{
				continue;
			}
			if (IsConditionMet(data))
			{
				SetStateInternal(data.Id, EAchievementState.UnlockedUnclaimed);
				ReportToPlatformSocial(data.Id);
				OnAchievementUnlocked.Invoke(data.Id);
				anyChanged = true;
			}
		}
		if (anyChanged)
		{
			OnAchievementsUpdated.Invoke();
		}
	}

	public void CheckWorldBaseCompletionAchievement(WorldData worldData)
	{
		if (worldData == null)
		{
			return;
		}
		if ((!worldData.IsBonusWorld && worldData.AreBaseLevelsCompleted()) || (worldData.IsBonusWorld && worldData.AreBonusLevelsCompleted()))
		{
			UnlockAchievement(string.Format(ACH_WORLD_BASE_TEMPLATE, worldData.Index));
		}
	}

	public void CheckBonusLevelCompletionAchievements(LevelSelectData selectData)
	{
		if (selectData == null || selectData.Worlds == null)
		{
			return;
		}
		for (int i = 0; i < selectData.Worlds.Count; i++)
		{
			WorldData worldData = selectData.Worlds[i];
			if (worldData != null && !worldData.AreBonusLevelsCompleted())
			{
				return;
			}
		}
		UnlockAchievement(ACH_BONUS);
	}

	public void UnlockAchievement(string achName)
	{
		if (string.IsNullOrEmpty(achName))
		{
			return;
		}
		bool stateChanged = false;
		if (m_Save != null && GetState(achName) == EAchievementState.Locked)
		{
			SetStateInternal(achName, EAchievementState.UnlockedUnclaimed);
			stateChanged = true;
		}
		ReportToPlatformSocial(achName);
		if (stateChanged)
		{
			OnAchievementUnlocked.Invoke(achName);
			OnAchievementsUpdated.Invoke();
		}
	}

	public bool TryClaim(string achId)
	{
		if (m_Save == null || string.IsNullOrEmpty(achId))
		{
			return false;
		}
		if (GetState(achId) != EAchievementState.UnlockedUnclaimed)
		{
			return false;
		}
		AchievementData data = m_Database != null ? m_Database.GetById(achId) : null;
		if (data == null)
		{
			return false;
		}
		SetStateInternal(achId, EAchievementState.Claimed);
		GrantRewards(data, notifyBoosters: true);
		UploadCloudSaveSafe();
		OnAchievementClaimed.Invoke(achId);
		OnAchievementsUpdated.Invoke();
		return true;
	}

	public int ClaimAll()
	{
		if (m_Save == null || m_Database == null || m_Database.Achievements == null)
		{
			return 0;
		}
		int claimedCount = 0;
		List<string> claimedIds = new List<string>();
		for (int i = 0; i < m_Database.Achievements.Count; i++)
		{
			AchievementData data = m_Database.Achievements[i];
			if (data != null && GetState(data.Id) == EAchievementState.UnlockedUnclaimed)
			{
				SetStateInternal(data.Id, EAchievementState.Claimed);
				GrantRewards(data, notifyBoosters: false);
				claimedIds.Add(data.Id);
				claimedCount++;
			}
		}
		if (claimedCount > 0)
		{
			if (m_Boosters != null)
			{
				m_Boosters.NotifyInventoryChanged();
			}
			UploadCloudSaveSafe();
			for (int i = 0; i < claimedIds.Count; i++)
			{
				OnAchievementClaimed.Invoke(claimedIds[i]);
			}
			OnAchievementsUpdated.Invoke();
		}
		return claimedCount;
	}

	private void GrantRewards(AchievementData data, bool notifyBoosters)
	{
		if (m_Boosters == null || data == null || data.Rewards == null)
		{
			return;
		}
		for (int i = 0; i < data.Rewards.Count; i++)
		{
			BoosterReward reward = data.Rewards[i];
			if (reward.Amount > 0)
			{
				m_Boosters.AddBooster(reward.Type, reward.Amount, notifyBoosters);
			}
		}
	}

	private bool IsConditionMet(AchievementData data)
	{
		GetProgress(data, out int current, out int target);
		return target > 0 && current >= target;
	}

	private void CountCompletedLevels(List<LevelData> levels, out int completed, out int total, bool clampZeroToOne = true)
	{
		completed = 0;
		total = 0;
		if (levels == null)
		{
			if (clampZeroToOne)
			{
				total = 1;
			}
			return;
		}
		for (int i = 0; i < levels.Count; i++)
		{
			LevelData lvl = levels[i];
			if (lvl == null)
			{
				continue;
			}
			total++;
			if (IsLevelCompletedSafe(lvl))
			{
				completed++;
			}
		}
		if (clampZeroToOne && total == 0)
		{
			total = 1;
		}
	}

	private bool IsSpecificLevelCompleted(AchievementData data)
	{
		if (data.TargetLevel != null)
		{
			return IsLevelCompletedSafe(data.TargetLevel);
		}
		if (!string.IsNullOrEmpty(data.TargetLevelDisplayName))
		{
			if (m_Database != null && m_Database.LevelSelectData != null)
			{
				LevelData found = m_Database.LevelSelectData.GetLevelFromDisplayName(data.TargetLevelDisplayName);
				if (found != null)
				{
					return IsLevelCompletedSafe(found);
				}
			}
			if (m_Save != null)
			{
				string key = string.Format(LEVEL_KEY_FORMAT, data.TargetLevelDisplayName);
				return m_Save.Load(key, -1) != -1;
			}
		}
		return false;
	}

	private bool IsLevelCompletedSafe(LevelData levelData)
	{
		if (levelData == null || m_Save == null)
		{
			return false;
		}
		return m_Save.IsLevelCompleted(levelData);
	}

	private void SetStateInternal(string achId, EAchievementState state)
	{
		if (m_Save != null && !string.IsNullOrEmpty(achId))
		{
			m_Save.Save<int>(GetSaveKey(achId), (int)state);
		}
	}

	private void ReportToPlatformSocial(string achName)
	{
		if (Application.isEditor)
		{
			return;
		}
		string achID = achName;
		if (AchievementMap.ContainsKey(achName))
		{
			achID = AchievementMap[achName];
		}
		if (!Social.localUser.authenticated)
		{
			return;
		}
		Social.ReportProgress(achID, 100.0, delegate(bool result)
		{
			Debug.Log("UnlockAchievement: " + achName + "(" + achID + "), result" + result);
		});
	}

	private static void UploadCloudSaveSafe()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (GolfManager.Instance != null && GolfManager.Instance.Platform != null && GolfManager.Instance.Platform.CloudSaveManager != null)
		{
			GolfManager.Instance.Platform.CloudSaveManager.UploadSave();
		}
	}

	public static string GetSaveKey(string achId)
	{
		return string.Format(SAVE_KEY_FORMAT, achId);
	}

	static AchievementManager()
	{
		AchievementMap = new Dictionary<string, string>
		{
			{ "ach_w1end", "CgkIu7GVj4oYEAIQAQ" },
			{ "ach_w2end", "CgkIu7GVj4oYEAIQAg" },
			{ "ach_w3end", "CgkIu7GVj4oYEAIQAw" },
			{ "ach_w4end", "CgkIu7GVj4oYEAIQBA" },
			{ "ach_w5end", "CgkIu7GVj4oYEAIQBQ" },
			{ "ach_w6end", "CgkIu7GVj4oYEAIQBg" },
			{ "ach_w7end", "CgkIu7GVj4oYEAIQBw" },
			{ "ach_w8end", "CgkIu7GVj4oYEAIQCA" },
			{ "ach_w9end", "CgkIu7GVj4oYEAIQCQ" },
			{ "ach_w10end", "CgkIu7GVj4oYEAIQDg" },
			{ "ach_bonus", "CgkIu7GVj4oYEAIQCg" },
			{ "ach_credits", "CgkIu7GVj4oYEAIQCw" }
		};
	}
}
