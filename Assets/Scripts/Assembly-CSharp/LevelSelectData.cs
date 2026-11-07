using System.Collections.Generic;
using UnityEngine;
using System;
[CreateAssetMenu(fileName = "LevelSelect", menuName = "GolfPeaks/Level Select", order = 0)]
public class LevelSelectData : ScriptableObject
{
	public List<WorldData> Worlds;

	public WorldData GetWorld(LevelData levelData)
	{
		return null;
	}

	public LevelData GetPrevLevel(LevelData levelData)
	{
		return null;
	}

	public LevelData GetNextLevel(LevelData levelData)
	{
		return null;
	}

	public LevelData GetNextBaseLevel(LevelData levelData)
	{
		return null;
	}

	public WorldData GetNextWorld(WorldData data)
	{
		return null;
	}

	public LevelData GetLevelFromDisplayName(string displayName)
	{
		return null;
	}
}
