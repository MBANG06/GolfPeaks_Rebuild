using LSTools;
using System;using UnityEngine;
public class SaveManager
{
	public readonly AEvent OnSaveLoaded;

	private readonly AEvent OnCloudSaveOpened;

	private readonly AEventBinder m_Binder;

	private const string CLOUD_SAVE_NAME = "save";

	private const string LEVEL_PREFIX = "lev";

	private const string LEVEL_FORMAT = "lev_{0}";

	private const string LAST_PLAYED = "sav_lastplayed";

	private const int INVALID_MOVE_COUNT = -1;

	private const string SAVENAME_EXTENSION = ".ES3";

	private const string SETTINGS_SAVE_FILE = "Settings.ES3";

	private const string DEFAULT_FILE = "SaveData.ES3";

	private static ES3File m_SettingsFile;

	private static ES3File m_SaveFile;

	private bool m_CloudSaveLoadedOnStart;

	public bool IsSaveLoaded { get; private set; }

	public bool WasCloudSaveSynced { get; private set; }

	public ES3File SaveFile => null;

	public string LastPlayedLevel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void LoadLocalSaveData()
	{
	}

	private ES3File TryLoadSaveFile(string path)
	{
		return null;
	}

	private ES3File TryLoadSaveFile()
	{
		return null;
	}

	public void Uninitialize()
	{
	}

	public void Save<T>(string key, object value)
	{
	}

	public void SaveSetting<T>(string key, object value)
	{
	}

	public T LoadSetting<T>(string key, T defaultValue)
	{
		return default;
	}

	public T Load<T>(string key, T defaultValue)
	{
		return default;
	}

	public bool IsLevelCompleted(LevelData data)
	{
		return false;
	}

	public void SetLevelCompleted(LevelData data, int moveCount)
	{
	}

	private void SetLevelCompleted(string levelKey, int moveCount)
	{
	}

	public void ClearSaveData()
	{
	}

	private string GetLevelKey(LevelData data)
	{
		return null;
	}

	public void OpenCloudSave()
	{
	}

	private void RequestWriteCloudSave()
	{
		WriteCloudSave();
	}

	private void WriteCloudSave()
	{
	}

	private void DeleteCloudSave()
	{
	}
}
