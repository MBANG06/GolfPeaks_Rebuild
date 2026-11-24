using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelSelect", menuName = "GolfPeaks/Level Select", order = 0)]
public class LevelSelectData : ScriptableObject
{
	public List<WorldData> Worlds;

	public LevelSelectData()
	{
		Worlds = new List<WorldData>();
	}

	public WorldData GetWorld(LevelData levelData)
	{
		for (int i = 0; i < Worlds.Count; i++)
		{
			WorldData worldData = Worlds[i];
			if (worldData != null && worldData.Levels.Contains(levelData))
			{
				return worldData;
			}
		}
		return null;
	}

	public LevelData GetPrevLevel(LevelData levelData)
	{
		WorldData world = GetWorld(levelData);
		for (int i = 0; i < Worlds.Count; i++)
		{
			WorldData worldData = Worlds[i];
			if (worldData != null && (world == null || world == worldData))
			{
				for (int j = 0; j < worldData.Levels.Count; j++)
				{
					if (levelData == worldData.Levels[j] && j > 0)
					{
						return worldData.Levels[j - 1];
					}
				}
			}
		}
		return null;
	}

	public LevelData GetNextLevel(LevelData levelData)
	{
		WorldData world = GetWorld(levelData);
		for (int i = 0; i < Worlds.Count; i++)
		{
			WorldData worldData = Worlds[i];
			if (worldData != null && (world == null || world == worldData))
			{
				for (int j = 0; j < worldData.Levels.Count; j++)
				{
					if (levelData == worldData.Levels[j] && j < worldData.Levels.Count - 1)
					{
						return worldData.Levels[j + 1];
					}
				}
			}
		}
		return null;
	}

	public LevelData GetNextBaseLevel(LevelData levelData)
	{
		WorldData world = GetWorld(levelData);
		for (int i = 0; i < Worlds.Count; i++)
		{
			WorldData worldData = Worlds[i];
			if (worldData != null && (world == null || world == worldData))
			{
				for (int j = 0; j < worldData.BaseLevels.Count; j++)
				{
					if (levelData == worldData.BaseLevels[j] && j < worldData.BaseLevels.Count - 1)
					{
						return worldData.BaseLevels[j + 1];
					}
				}
			}
		}
		return null;
	}

	public WorldData GetNextWorld(WorldData data)
	{
		for (int i = 0; i < Worlds.Count - 1; i++)
		{
			if (data == Worlds[i])
			{
				return Worlds[i + 1];
			}
		}
		return null;
	}

	public LevelData GetLevelFromDisplayName(string displayName)
	{
		if (string.IsNullOrEmpty(displayName))
		{
			return null;
		}
		for (int i = 0; i < Worlds.Count; i++)
		{
			WorldData worldData = Worlds[i];
			if (worldData != null)
			{
				for (int j = 0; j < worldData.Levels.Count; j++)
				{
					LevelData levelData = worldData.Levels[j];
					if (levelData != null && displayName == levelData.GetDisplayName())
					{
						return levelData;
					}
				}
			}
		}
		return null;
	}
}
