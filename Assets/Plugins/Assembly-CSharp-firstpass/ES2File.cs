using System.ComponentModel;
using System;using System.IO;using System.Runtime.CompilerServices;using UnityEngine;
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ES2File
{
	public static void Delete(ES2Settings settings)
	{
	}

	public static void DeleteFile(ES2Settings settings)
	{
	}

	public static void Delete(string identifier)
	{
	}

	public static bool Exists(ES2Settings settings)
	{
		return false;
	}

	private static bool CheckForTagInBytes(string tag, byte[] bytes)
	{
		return false;
	}

	public static void CreateFolder(string identifier)
	{
		DirectoryInfo directoryInfo = Directory.CreateDirectory(identifier);
	}

	public static void Rename(ES2Settings settings, ES2Settings newSettings)
	{
	}

	public static void MoveFile(ES2Settings settings, ES2Settings newSettings)
	{
	}

	public static string[] GetFolders(ES2Settings settings)
	{
		return null;
	}

	public static string[] GetFiles(ES2Settings settings)
	{
		return null;
	}

	public static string[] GetFiles(ES2Settings settings, string extension)
	{
		return null;
	}

	public static string[] GetTags(ES2Settings settings)
	{
		return null;
	}
}
