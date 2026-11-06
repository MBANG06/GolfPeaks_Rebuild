using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewWorld", menuName = "GolfPeaks/New World", order = 1)]
public class WorldData : ScriptableObject
{
	public string Name;

	public int Index;

	public AudioClip BGMusic;

	public WorldPaletteData Palette;

	public bool IsBonusWorld;

	public List<LevelData> BaseLevels;

	public List<LevelData> BonusLevels;

	[NonSerialized]
	private List<LevelData> m_Levels;

	public List<LevelData> Levels => null;

	private void OnValidate()
	{
	}

	public LevelData GetPreviousLevel(LevelData data)
	{
		return null;
	}

	public bool AreBaseLevelsCompleted()
	{
		return false;
	}

	public bool AreBonusLevelsCompleted()
	{
		return false;
	}

	public bool AreAllLevelsCompleted()
	{
		return false;
	}
}
