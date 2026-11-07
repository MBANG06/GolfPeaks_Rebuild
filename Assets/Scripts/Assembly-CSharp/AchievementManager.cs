using System.Collections.Generic;
using System;using UnityEngine;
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
	}

	public void CheckBonusLevelCompletionAchievements(LevelSelectData selectData)
	{
	}

	public void UnlockAchievement(string achName)
	{
	}
}
