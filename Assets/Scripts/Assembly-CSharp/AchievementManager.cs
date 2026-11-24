using System.Collections.Generic;
using System;
using UnityEngine;
public class AchievementManager
{
	private const string ACH_WORLD_BASE_TEMPLATE = "ach_w{0}end";

	private const string ACH_BONUS = "ach_bonus";

	public static readonly Dictionary<string, string> AchievementMap;

	public void ShowUI()
	{
		Social.ShowAchievementsUI();
	}

	public void CheckWorldBaseCompletionAchievement(WorldData worldData)
	{
		if ((!worldData.IsBonusWorld && worldData.AreBaseLevelsCompleted()) || (worldData.IsBonusWorld && worldData.AreBonusLevelsCompleted()))
		{
			UnlockAchievement(string.Format(ACH_WORLD_BASE_TEMPLATE, worldData.Index));
		}
	}

	public void CheckBonusLevelCompletionAchievements(LevelSelectData selectData)
	{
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
		if (Application.isEditor)
		{
			return;
		}
		string achID = achName;
		if (AchievementMap.ContainsKey(achName))
		{
			achID = AchievementMap[achName];
		}
		Social.ReportProgress(achID, 100.0, delegate(bool result)
		{
			Debug.Log("UnlockAchievement: " + achName + "(" + achID + "), result" + result);
		});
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