using System;
using UnityEngine;
using System.Collections;using System.Collections.Generic;using System.IO;using System.Runtime.CompilerServices;using System.Text;using ES3Internal;
public static class ES3
{
	public enum Location
	{
		File = 0,
		PlayerPrefs = 1,
		Memory = 2,
		Resources = 3
	}

	public enum Directory
	{
		PersistentDataPath = 0,
		DataPath = 1
	}

	public enum EncryptionType
	{
		None = 0,
		AES = 1
	}

	public enum Format
	{
		JSON = 0
	}

	public enum ReferenceMode
	{
		ByRef = 0,
		ByValue = 1,
		ByRefAndValue = 2
	}

	public static string backupFileSuffix;

	public static string temporaryFileSuffix;

	public static void Save<T>(string key, object value)
	{
	}

	public static void Save<T>(string key, object value, ES3Settings settings)
	{
	}

	public static void Save<T>(string key, object value, string filePath)
	{
	}

	public static void Save<T>(string key, object value, string filePath, ES3Settings settings)
	{
	}

	public static void SaveRaw(byte[] bytes)
	{
	}

	public static void SaveRaw(byte[] bytes, string filePath)
	{
	}

	public static void SaveRaw(byte[] bytes, string filePath, ES3Settings settings)
	{
	}

	public static void SaveRaw(byte[] bytes, ES3Settings settings)
	{
	}

	public static void SaveRaw(string str)
	{
	}

	public static void SaveRaw(string str, string filePath)
	{
	}

	public static void SaveRaw(string str, string filePath, ES3Settings settings)
	{
	}

	public static void SaveRaw(string str, ES3Settings settings)
	{
		Encoding encoding = settings.encoding;
		byte[] bytes = encoding.GetBytes(str);
		SaveRaw(bytes, settings);
	}

	public static void AppendRaw(byte[] bytes)
	{
	}

	public static void AppendRaw(byte[] bytes, string filePath, ES3Settings settings)
	{
	}

	public static void AppendRaw(byte[] bytes, ES3Settings settings)
	{
	}

	public static void AppendRaw(string str)
	{
	}

	public static void AppendRaw(string str, string filePath, ES3Settings settings)
	{
	}

	public static void AppendRaw(string str, ES3Settings settings)
	{
	}

	public static void SaveImage(Texture2D texture, string imagePath)
	{
	}

	public static void SaveImage(Texture2D texture, string imagePath, ES3Settings settings)
	{
	}

	public static void SaveImage(Texture2D texture, ES3Settings settings)
	{
	}

	public static T Load<T>(string key)
	{
		return default;
	}

	public static T Load<T>(string key, string filePath)
	{
		return default;
	}

	public static T Load<T>(string key, string filePath, ES3Settings settings)
	{
		return default;
	}

	public static T Load<T>(string key, ES3Settings settings)
	{
		return default;
	}

	public static T Load<T>(string key, T defaultValue)
	{
		return default;
	}

	public static T Load<T>(string key, string filePath, T defaultValue)
	{
		return default;
	}

	public static T Load<T>(string key, string filePath, T defaultValue, ES3Settings settings)
	{
		return default;
	}

	public static T Load<T>(string key, T defaultValue, ES3Settings settings)
	{
		return default;
	}

	public static void LoadInto<T>(string key, T obj) where T : class
	{
	}

	public static void LoadInto<T>(string key, string filePath, T obj) where T : class
	{
	}

	public static void LoadInto<T>(string key, string filePath, T obj, ES3Settings settings) where T : class
	{
	}

	public static void LoadInto<T>(string key, T obj, ES3Settings settings) where T : class
	{
	}

	public static byte[] LoadRawBytes()
	{
		return null;
	}

	public static byte[] LoadRawBytes(string filePath)
	{
		return null;
	}

	public static byte[] LoadRawBytes(string filePath, ES3Settings settings)
	{
		return null;
	}

	public static byte[] LoadRawBytes(ES3Settings settings)
	{
		return null;
	}

	public static string LoadRawString()
	{
		return null;
	}

	public static string LoadRawString(string filePath)
	{
		return null;
	}

	public static string LoadRawString(string filePath, ES3Settings settings)
	{
		return null;
	}

	public static string LoadRawString(ES3Settings settings)
	{
		return null;
	}

	public static Texture2D LoadImage(string imagePath)
	{
		return null;
	}

	public static Texture2D LoadImage(string imagePath, ES3Settings settings)
	{
		return null;
	}

	public static Texture2D LoadImage(ES3Settings settings)
	{
		byte[] bytes = LoadRawBytes(settings);
		return LoadImage(bytes);
	}

	public static Texture2D LoadImage(byte[] bytes)
	{
		return null;
	}

	public static AudioClip LoadAudio(string audioFilePath)
	{
		return null;
	}

	public static AudioClip LoadAudio(string audioFilePath, ES3Settings settings)
	{
		return null;
	}

	public static void DeleteFile()
	{
	}

	public static void DeleteFile(string filePath)
	{
	}

	public static void DeleteFile(string filePath, ES3Settings settings)
	{
	}

	public static void DeleteFile(ES3Settings settings)
	{
	}

	public static void CopyFile(string oldFilePath, string newFilePath)
	{
	}

	public static void CopyFile(string oldFilePath, string newFilePath, ES3Settings oldSettings, ES3Settings newSettings)
	{
	}

	public static void CopyFile(ES3Settings oldSettings, ES3Settings newSettings)
	{
	}

	public static void RenameFile(string oldFilePath, string newFilePath)
	{
	}

	public static void RenameFile(string oldFilePath, string newFilePath, ES3Settings oldSettings, ES3Settings newSettings)
	{
	}

	public static void RenameFile(ES3Settings oldSettings, ES3Settings newSettings)
	{
	}

	public static void DeleteDirectory(string directoryPath)
	{
	}

	public static void DeleteDirectory(string directoryPath, ES3Settings settings)
	{
	}

	public static void DeleteDirectory(ES3Settings settings)
	{
	}

	public static void DeleteKey(string key)
	{
	}

	public static void DeleteKey(string key, string filePath)
	{
	}

	public static void DeleteKey(string key, string filePath, ES3Settings settings)
	{
	}

	public static void DeleteKey(string key, ES3Settings settings)
	{
	}

	public static bool KeyExists(string key)
	{
		return false;
	}

	public static bool KeyExists(string key, string filePath)
	{
		return false;
	}

	public static bool KeyExists(string key, string filePath, ES3Settings settings)
	{
		return false;
	}

	public static bool KeyExists(string key, ES3Settings settings)
	{
		return false;
	}

	public static bool FileExists()
	{
		return false;
	}

	public static bool FileExists(string filePath)
	{
		return false;
	}

	public static bool FileExists(string filePath, ES3Settings settings)
	{
		return false;
	}

	public static bool FileExists(ES3Settings settings)
	{
		return false;
	}

	public static bool DirectoryExists(string folderPath)
	{
		return false;
	}

	public static bool DirectoryExists(string folderPath, ES3Settings settings)
	{
		return false;
	}

	public static bool DirectoryExists(ES3Settings settings)
	{
		return false;
	}

	public static string[] GetKeys()
	{
		return null;
	}

	public static string[] GetKeys(string filePath)
	{
		return null;
	}

	public static string[] GetKeys(string filePath, ES3Settings settings)
	{
		return null;
	}

	public static string[] GetKeys(ES3Settings settings)
	{
		return null;
	}

	public static string[] GetFiles()
	{
		return null;
	}

	public static string[] GetFiles(string directoryPath)
	{
		return null;
	}

	public static string[] GetFiles(string directoryPath, ES3Settings settings)
	{
		return null;
	}

	public static string[] GetFiles(ES3Settings settings)
	{
		return null;
	}

	public static string[] GetDirectories()
	{
		return null;
	}

	public static string[] GetDirectories(string directoryPath)
	{
		return null;
	}

	public static string[] GetDirectories(string directoryPath, ES3Settings settings)
	{
		return null;
	}

	public static string[] GetDirectories(ES3Settings settings)
	{
		return null;
	}

	public static void CreateBackup()
	{
	}

	public static void CreateBackup(string filePath)
	{
	}

	public static void CreateBackup(string filePath, ES3Settings settings)
	{
	}

	public static void CreateBackup(ES3Settings settings)
	{
	}

	public static bool RestoreBackup(string filePath)
	{
		return false;
	}

	public static bool RestoreBackup(string filePath, ES3Settings settings)
	{
		return false;
	}

	public static bool RestoreBackup(ES3Settings settings)
	{
		return false;
	}

	public static DateTime GetTimestamp()
	{
		return default;
	}

	public static DateTime GetTimestamp(string filePath)
	{
		return default;
	}

	public static DateTime GetTimestamp(string filePath, ES3Settings settings)
	{
		return default;
	}

	public static DateTime GetTimestamp(ES3Settings settings)
	{
		return default;
	}

	public static void Init()
	{
		ES3Settings.LoadDefaults();
		ES3TypeMgr.Init();
	}
}
