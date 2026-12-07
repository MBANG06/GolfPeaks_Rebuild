using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AchievementDatabase", menuName = "GolfPeaks/Achievement Database", order = 12)]
public class AchievementDatabase : ScriptableObject
{
	public const string RESOURCES_PATH = "Data/AchievementDatabase";

	public LevelSelectData LevelSelectData;

	public List<AchievementData> Achievements = new List<AchievementData>();

	public AchievementData GetById(string id)
	{
		if (string.IsNullOrEmpty(id) || Achievements == null)
		{
			return null;
		}
		for (int i = 0; i < Achievements.Count; i++)
		{
			AchievementData achievementData = Achievements[i];
			if (achievementData != null && achievementData.Id == id)
			{
				return achievementData;
			}
		}
		return null;
	}

	public WorldData GetWorldData(int worldIndex)
	{
		if (LevelSelectData == null || LevelSelectData.Worlds == null)
		{
			return null;
		}
		for (int i = 0; i < LevelSelectData.Worlds.Count; i++)
		{
			WorldData worldData = LevelSelectData.Worlds[i];
			if (worldData != null && worldData.Index == worldIndex)
			{
				return worldData;
			}
		}
		return null;
	}
}
