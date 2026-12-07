using System.Collections.Generic;
using UnityEngine;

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
		OverrideLevelName = string.Empty;
		UnlockAchievementName = string.Empty;
		HorizontalCameraData = new LevelCameraData();
		VerticalCameraData = new LevelCameraData();
		VerticalIPXCameraData = new LevelCameraData();
		ThumbnailCameraData = new LevelCameraData();
		UnlockRequiredLevels = new List<LevelData>();
	}

	public LevelData(LevelData data)
	{
		OverrideLevelName = string.Empty;
		UnlockAchievementName = string.Empty;
		HorizontalCameraData = new LevelCameraData();
		VerticalCameraData = new LevelCameraData();
		VerticalIPXCameraData = new LevelCameraData();
		ThumbnailCameraData = new LevelCameraData();
		UnlockRequiredLevels = new List<LevelData>();
		Copy(data);
	}

	public void Copy(LevelData data)
	{
		ParentWorld = data.ParentWorld;
		Level = data.Level;
		Cards = data.Cards;
		HorizontalCameraData = data.HorizontalCameraData;
		VerticalCameraData = data.VerticalCameraData;
		VerticalIPXCameraData = data.VerticalIPXCameraData;
		ThumbnailCameraData = data.ThumbnailCameraData;
		IsAlwaysUnlocked = data.IsAlwaysUnlocked;
		PreviousLevelUnlocks = data.PreviousLevelUnlocks;
		UnlockRequiredLevels = data.UnlockRequiredLevels;
		TutorialWindow = data.TutorialWindow;
	}

	public string GetDisplayName()
	{
		string text = base.name;
		if (ParentWorld != null)
		{
			int num = ParentWorld.Levels.IndexOf(this) + 1;
			text = string.Format(DISPLAY_FORMAT, ParentWorld.Index, num);
		}
		if (!string.IsNullOrEmpty(OverrideLevelName))
		{
			text = OverrideLevelName;
		}
		return text;
	}

	public bool IsCompleted()
	{
		GolfManager instance = GolfManager.Instance;
		SaveManager save = (instance != null) ? instance.Save : null;
		if (save == null)
		{
			return false;
		}
		return save.IsLevelCompleted(this);
	}

	public bool IsUnlocked()
	{
		if (IsAlwaysUnlocked)
		{
			return true;
		}
		GolfManager instance = GolfManager.Instance;
		if (instance == null)
		{
			return false;
		}
		if (instance.Options != null && instance.Options.DEBUG_UnlockAll)
		{
			return true;
		}
		SaveManager save = instance.Save;
		if (save == null)
		{
			return false;
		}
		if (save.IsLevelCompleted(this))
		{
			return true;
		}
		if (PreviousLevelUnlocks && ParentWorld != null)
		{
			LevelData previousLevel = ParentWorld.GetPreviousLevel(this);
			if (previousLevel != null && save.IsLevelCompleted(previousLevel))
			{
				return true;
			}
		}
		if (UnlockRequiredLevels != null && UnlockRequiredLevels.Count > 0)
		{
			LevelData levelData = UnlockRequiredLevels[0];
			if (levelData != null && save.IsLevelCompleted(levelData))
			{
				return true;
			}
		}
		return false;
	}

	public WorldPaletteData GetPalette()
	{
		if (OverridePalette != null)
		{
			return OverridePalette;
		}
		if (ParentWorld != null)
		{
			return ParentWorld.Palette;
		}
		return null;
	}
}
