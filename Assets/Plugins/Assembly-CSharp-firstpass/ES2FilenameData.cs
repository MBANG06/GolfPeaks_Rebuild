using System.ComponentModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public struct ES2FilenameData
{
	public enum PathType
	{
		File = 0,
		Folder = 1,
		URL = 2
	}

	public string fullString;

	public string persistentPath;

	public string userFolder;

	public string filename;

	public string extension;

	public string tag;

	public string playerPrefsPath;

	public string filePath;

	public PathType pathType;

	public bool isAbsolute;

	public static string persistentDataPath;

	public string directoryPath => null;

	public string resourcesPath => null;

	public ES2FilenameData(string path, ES2Settings settings, bool useParameters)
	{
		fullString = null;
		persistentPath = null;
		userFolder = null;
		filename = null;
		extension = null;
		tag = null;
		playerPrefsPath = null;
		filePath = null;
		pathType = PathType.File;
		isAbsolute = false;
	}

	public ES2FilenameData(string path, ES2Settings settings)
	{
		fullString = null;
		persistentPath = null;
		userFolder = null;
		filename = null;
		extension = null;
		tag = null;
		playerPrefsPath = null;
		filePath = null;
		pathType = PathType.File;
		isAbsolute = false;
	}

	public void Init(string path, ES2Settings settings, bool useParameters)
	{
	}

	private void ProcessParameter(string name, string value, ES2Settings settings)
	{
	}

	private static PathType GetPathType(string path)
	{
		return PathType.File;
	}

	private static bool PathIsURL(string path)
	{
		return false;
	}

	private static bool PathIsAbsolute(string path)
	{
		return false;
	}

	private static bool PathIsFolder(string path)
	{
		return false;
	}

	public bool HasTag()
	{
		return false;
	}

	public static string GetPersistentPath()
	{
		return null;
	}

	public bool IsURL()
	{
		return false;
	}

	public bool IsFolder()
	{
		return false;
	}

	public bool IsFile()
	{
		return false;
	}

	public bool IsAbsolute()
	{
		return false;
	}

	public string GetSavePath(ES2Settings.SaveLocation saveLocation)
	{
		return null;
	}
}
