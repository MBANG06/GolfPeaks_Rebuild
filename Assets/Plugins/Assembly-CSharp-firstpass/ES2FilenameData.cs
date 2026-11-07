using System.ComponentModel;
using System;using System.IO;using System.Runtime.CompilerServices;using UnityEngine;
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
		if (PathIsURL(path))
		{
			return PathType.URL;
		}
		return PathIsFolder(path) ? PathType.Folder : PathType.File;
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
		//IL_0010: Expected Obj, but got I4
		object obj = pathType - 2;
		return obj == null;
	}

	public bool IsFolder()
	{
		//IL_0010: Expected Obj, but got I4
		object obj = pathType - 1;
		return obj == null;
	}

	public bool IsFile()
	{
		return pathType == PathType.File;
	}

	public bool IsAbsolute()
	{
		return isAbsolute;
	}

	public string GetSavePath(ES2Settings.SaveLocation saveLocation)
	{
		return null;
	}
}
