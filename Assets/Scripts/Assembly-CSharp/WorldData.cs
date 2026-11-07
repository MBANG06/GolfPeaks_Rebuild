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
		m_Levels = null;
	}

	public LevelData GetPreviousLevel(LevelData data)
	{
		List<LevelData> levels = Levels;
		if (levels != null)
		{
			if (!((List<object>)(object)levels).Contains((object)data))
			{
				goto IL_00d6;
			}
			List<LevelData> levels2 = Levels;
			if (levels2 != null)
			{
				int num = ((List<object>)(object)levels2).IndexOf((object)data);
				int index = num - 1;
				if (num < 1)
				{
					goto IL_00d6;
				}
				List<LevelData> levels3 = Levels;
				if (levels3 != null)
				{
					return (LevelData)((List<object>)(object)levels3)[index];
				}
			}
		}
		return (LevelData)(object)new NullReferenceException();
		IL_00d6:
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
		if (AreBaseLevelsCompleted())
		{
			return AreBonusLevelsCompleted();
		}
		return false;
	}
}
