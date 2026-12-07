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

	public List<LevelData> Levels
	{
		get
		{
			if (m_Levels == null)
			{
				m_Levels = new List<LevelData>();
				if (BaseLevels != null)
				{
					m_Levels.AddRange(BaseLevels);
				}
				if (BonusLevels != null)
				{
					m_Levels.AddRange(BonusLevels);
				}
			}
			return m_Levels;
		}
	}

	private void OnValidate()
	{
		m_Levels = null;
	}

	public LevelData GetPreviousLevel(LevelData data)
	{
		int num = Levels.IndexOf(data);
		if (num < 1)
		{
			return null;
		}
		return Levels[num - 1];
	}

	public bool AreBaseLevelsCompleted()
	{
		if (BaseLevels == null)
		{
			return true;
		}
		for (int i = 0; i < BaseLevels.Count; i++)
		{
			LevelData levelData = BaseLevels[i];
			if (levelData != null && !levelData.IsCompleted())
			{
				return false;
			}
		}
		return true;
	}

	public bool AreBonusLevelsCompleted()
	{
		if (BonusLevels == null)
		{
			return true;
		}
		for (int i = 0; i < BonusLevels.Count; i++)
		{
			LevelData levelData = BonusLevels[i];
			if (levelData != null && !levelData.IsCompleted())
			{
				return false;
			}
		}
		return true;
	}

	public bool AreAllLevelsCompleted()
	{
		return AreBaseLevelsCompleted() && AreBonusLevelsCompleted();
	}
}
