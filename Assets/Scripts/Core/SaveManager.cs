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

	public ES3File SaveFile => m_SaveFile;

	public string LastPlayedLevel
	{
		get
		{
			return Load(LAST_PLAYED, string.Empty);
		}
		set
		{
			Save<object>(LAST_PLAYED, value);
		}
	}

	public SaveManager()
	{
		OnSaveLoaded = new AEvent();
		OnCloudSaveOpened = new AEvent();
		m_Binder = new AEventBinder();
		m_CloudSaveLoadedOnStart = false;
		LoadLocalSaveData();
	}

	private void LoadLocalSaveData()
	{
		m_SettingsFile = TryLoadSaveFile(SETTINGS_SAVE_FILE);
		m_SaveFile = TryLoadSaveFile();
	}

	private ES3File TryLoadSaveFile(string path)
	{
		try
		{
			return new ES3File(path);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			if (ES3.FileExists(path))
			{
				string text = DateTime.Now.ToFileTime().ToString() + "-" + path;
				ES3.CopyFile(path, text);
				ES3.DeleteFile(path);
			}
			return new ES3File(path);
		}
	}

	private ES3File TryLoadSaveFile()
	{
		try
		{
			bool hasSave = ES3.FileExists(DEFAULT_FILE);
			ES3File eS3File = new ES3File();
			IsSaveLoaded = hasSave;
			OnSaveLoaded.Invoke();
			return eS3File;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			if (ES3.FileExists(DEFAULT_FILE))
			{
				string text = DateTime.Now.ToFileTime().ToString() + "-" + DEFAULT_FILE;
				ES3.CopyFile(DEFAULT_FILE, text);
				ES3.DeleteFile();
			}
			ES3File eS3File2 = new ES3File();
			IsSaveLoaded = false;
			OnSaveLoaded.Invoke();
			return eS3File2;
		}
	}

	public void Uninitialize()
	{
		m_SaveFile?.Sync();
		m_SettingsFile?.Sync();
		m_Binder.Unbind();
	}

	public void Save<T>(string key, object value)
	{
		if (m_SaveFile == null)
		{
			m_SaveFile = TryLoadSaveFile();
		}
		m_SaveFile.Save<T>(key, value);
		ES3.Save<T>(key, value, m_SaveFile.settings);
		m_SaveFile.Sync();
		IsSaveLoaded = true;
	}

	public void SaveSetting<T>(string key, object value)
	{
		if (m_SettingsFile == null)
		{
			m_SettingsFile = TryLoadSaveFile(SETTINGS_SAVE_FILE);
		}
		m_SettingsFile.Save<T>(key, value);
		ES3.Save<T>(key, value, m_SettingsFile.settings);
		m_SettingsFile.Sync();
	}

	public T LoadSetting<T>(string key, T defaultValue)
	{
		if (m_SettingsFile == null)
		{
			return defaultValue;
		}
		if (!ES3.KeyExists(key, m_SettingsFile.settings))
		{
			return defaultValue;
		}
		return m_SettingsFile.Load<T>(key);
	}

	public T Load<T>(string key, T defaultValue)
	{
		if (m_SaveFile == null)
		{
			return defaultValue;
		}
		if (!ES3.KeyExists(key, m_SaveFile.settings))
		{
			return defaultValue;
		}
		return m_SaveFile.Load<T>(key);
	}

	public bool IsLevelCompleted(LevelData data)
	{
		if (data == null)
		{
			return false;
		}
		string levelKey = GetLevelKey(data);
		return Load(levelKey, INVALID_MOVE_COUNT) != INVALID_MOVE_COUNT;
	}

	public void SetLevelCompleted(LevelData data, int moveCount)
	{
		if (data != null)
		{
			string levelKey = GetLevelKey(data);
			SetLevelCompleted(levelKey, moveCount);
		}
	}

	private void SetLevelCompleted(string levelKey, int moveCount)
	{
		if (string.IsNullOrEmpty(levelKey))
		{
			return;
		}
		Load(levelKey, INVALID_MOVE_COUNT);
		if (moveCount < 0)
		{
			return;
		}
		Save<int>(levelKey, moveCount);
	}

	public void ClearSaveData()
	{
		ES3.DeleteFile();
		DeleteCloudSave();
		m_SaveFile = null;
		IsSaveLoaded = false;
	}

	private string GetLevelKey(LevelData data)
	{
		if (data == null)
		{
			return string.Empty;
		}
		return string.Format(LEVEL_FORMAT, data.GetDisplayName());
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
		if (GolfManager.Instance != null && GolfManager.Instance.Platform != null && GolfManager.Instance.Platform.CloudSaveManager != null)
		{
			Debug.Log("Uploading Cloud save...");
			GolfManager.Instance.Platform.CloudSaveManager.UploadSave();
		}
	}

	private void DeleteCloudSave()
	{
		if (GolfManager.Instance != null && GolfManager.Instance.Platform != null && GolfManager.Instance.Platform.CloudSaveManager != null)
		{
			Debug.Log("Removing cloud save...");
			GolfManager.Instance.Platform.CloudSaveManager.DeleteSave();
		}
	}
}
