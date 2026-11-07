using System.Collections.Generic;
using UnityEngine;
using System;using LSTools;
[CreateAssetMenu(fileName = "NewLevel", menuName = "GolfPeaks/New Level", order = 2)]
public class LevelData : ScriptableObject
{
	public WorldData ParentWorld;

	public Texture2D Thumbnail;

	public bool ForceThumbnail;

	public string OverrideLevelName;

	[Multiline(10)]
	public string Level;

	public string Cards;

	public LevelCameraData HorizontalCameraData;

	public LevelCameraData VerticalCameraData;

	public LevelCameraData VerticalIPXCameraData;

	public LevelCameraData ThumbnailCameraData;

	public bool IsAlwaysUnlocked;

	public bool PreviousLevelUnlocks;

	public List<LevelData> UnlockRequiredLevels;

	public UITutorialWindow TutorialWindow;

	public WorldPaletteData OverridePalette;

	public bool SkipWorldCompleteScreen;

	public bool UnlockAchievementAfterCompletion;

	public string UnlockAchievementName;

	public const string ASSET_EXTENSION = ".asset";

	private const string DISPLAY_FORMAT = "{0}-{1}";

	public LevelData()
	{
	}

	public LevelData(LevelData data)
	{
	}

	public void Copy(LevelData data)
	{
		ParentWorld = data.ParentWorld;
		Level = data.Level;
		HorizontalCameraData = data.HorizontalCameraData;
		VerticalIPXCameraData = data.VerticalIPXCameraData;
		IsAlwaysUnlocked = data.IsAlwaysUnlocked;
		PreviousLevelUnlocks = data.PreviousLevelUnlocks;
		UnlockRequiredLevels = data.UnlockRequiredLevels;
		TutorialWindow = data.TutorialWindow;
	}

	public string GetDisplayName()
	{
		return null;
	}

	public bool IsCompleted()
	{
		return false;
	}

	public bool IsUnlocked()
	{
		return false;
	}

	public WorldPaletteData GetPalette()
	{
		return null;
	}
}
