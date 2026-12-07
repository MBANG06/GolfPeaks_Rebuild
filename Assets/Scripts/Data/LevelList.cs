using System.Collections.Generic;
using UnityEngine;
using System;
[CreateAssetMenu(fileName = "LevelList", menuName = "GolfPeaks/Level List", order = 100)]
public class LevelList : ScriptableObject
{
	public List<LevelData> Levels;

	public LevelData GetLevel(string name)
	{
		if (!string.IsNullOrEmpty(name) && Levels != null)
		{
			return Levels.Find((LevelData x) => x != null && x.name == name);
		}
		return null;
	}

	public LevelList()
	{
		Levels = new List<LevelData>();
	}
}