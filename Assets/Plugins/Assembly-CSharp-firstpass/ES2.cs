using System.Collections.Generic;
using UnityEngine;
using System;using System.Buffers;using System.Reflection;using System.Runtime.CompilerServices;using System.Text;using Rewired;
public static class ES2
{
	public static bool initialised;

	public static void Init()
	{
	}

	public static void Save<T>(T param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(T param, string identifier)
	{
	}

	public static void Save<T>(T[] param, string identifier)
	{
	}

	public static void Save<T>(T[] param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(T[,] param, string identifier)
	{
	}

	public static void Save<T>(T[,] param, string identifier, ES2Settings settings)
	{
	}

	public static void Save2DArray<T>(T[,] param, string identifier)
	{
	}

	public static void Save2DArray<T>(T[,] param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(T[,,] param, string identifier)
	{
	}

	public static void Save<T>(T[,,] param, string identifier, ES2Settings settings)
	{
	}

	public static void Save3DArray<T>(T[,,] param, string identifier)
	{
	}

	public static void Save3DArray<T>(T[,,] param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<TKey, TValue>(Dictionary<TKey, TValue> param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<TKey, TValue>(Dictionary<TKey, TValue> param, string identifier)
	{
	}

	public static void Save<T>(List<T> param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(HashSet<T> param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(Queue<T> param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(Stack<T> param, string identifier, ES2Settings settings)
	{
	}

	public static void Save<T>(List<T> param, string identifier)
	{
	}

	public static void Save<T>(HashSet<T> param, string identifier)
	{
	}

	public static void Save<T>(Queue<T> param, string identifier)
	{
	}

	public static void Save<T>(Stack<T> param, string identifier)
	{
	}

	public static void SaveRaw(string param, string identifier)
	{
		Encoding uTF = Encoding.UTF8;
		byte[] bytes = uTF.GetBytes(param);
		SaveRaw(bytes, identifier);
	}

	public static void SaveRaw(string param, string identifier, ES2Settings settings)
	{
		Encoding uTF = Encoding.UTF8;
		byte[] bytes = uTF.GetBytes(param);
		SaveRaw(bytes, identifier, settings);
	}

	public static void SaveRaw(byte[] param, string identifier)
	{
	}

	public static void SaveRaw(byte[] param, string identifier, ES2Settings settings)
	{
	}

	public static void SaveRaw(TextAsset param, string identifier)
	{
	}

	public static void SaveRaw(TextAsset param, string identifier, ES2Settings settings)
	{
	}

	public static void AppendRaw(string param, string identifier)
	{
		Encoding uTF = Encoding.UTF8;
		byte[] bytes = uTF.GetBytes(param);
		AppendRaw(bytes, identifier);
	}

	public static void AppendRaw(string param, string identifier, ES2Settings settings)
	{
		Encoding uTF = Encoding.UTF8;
		byte[] bytes = uTF.GetBytes(param);
		AppendRaw(bytes, identifier, settings);
	}

	public static void AppendRaw(byte[] param, string identifier)
	{
	}

	public static void AppendRaw(byte[] param, string identifier, ES2Settings settings)
	{
	}

	public static void AppendRaw(TextAsset param, string identifier)
	{
	}

	public static void AppendRaw(TextAsset param, string identifier, ES2Settings settings)
	{
	}

	public static void SaveImage(Texture2D tex, string identifier)
	{
	}

	public static byte[] LoadRaw(string identifier)
	{
		return null;
	}

	public static byte[] LoadRaw(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static object LoadObject(string identifier)
	{
		return null;
	}

	public static object LoadObject(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static T Load<T>(string identifier, ES2Settings settings)
	{
		return default;
	}

	public static T Load<T>(string identifier)
	{
		return default;
	}

	public static void Load<T>(string identifier, T c) where T : class
	{
	}

	public static void Load<T>(string identifier, T c, ES2Settings settings) where T : class
	{
	}

	public static T[] LoadArray<T>(string identifier)
	{
		return null;
	}

	public static T[] LoadArray<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static void LoadArray<T>(string identifier, T[] c) where T : class
	{
	}

	public static void LoadArray<T>(string identifier, T[] c, ES2Settings settings) where T : class
	{
	}

	public static T[,] Load2DArray<T>(string identifier)
	{
		return null;
	}

	public static T[,] Load2DArray<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static T[,,] Load3DArray<T>(string identifier)
	{
		return null;
	}

	public static T[,,] Load3DArray<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string identifier)
	{
		return null;
	}

	public static Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static List<T> LoadList<T>(string identifier)
	{
		return null;
	}

	public static List<T> LoadList<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static void LoadList<T>(string identifier, List<T> c) where T : class
	{
	}

	public static void LoadList<T>(string identifier, List<T> c, ES2Settings settings) where T : class
	{
	}

	public static HashSet<T> LoadHashSet<T>(string identifier)
	{
		return null;
	}

	public static HashSet<T> LoadHashSet<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static Queue<T> LoadQueue<T>(string identifier)
	{
		return null;
	}

	public static Queue<T> LoadQueue<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static Stack<T> LoadStack<T>(string identifier)
	{
		return null;
	}

	public static Stack<T> LoadStack<T>(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static ES2Data LoadAll(string path)
	{
		return null;
	}

	public static ES2Data LoadAll(string identifier, ES2Settings settings)
	{
		return null;
	}

	public static Texture2D LoadImage(string path)
	{
		return null;
	}

	public static Texture2D LoadImage(byte[] bytes)
	{
		return null;
	}

	public static AudioClip LoadAudio(string path)
	{
		return null;
	}

	public static void CacheFile(string identifier)
	{
	}

	public static bool Exists(string identifier)
	{
		return false;
	}

	public static bool Exists(string identifier, ES2Settings settings)
	{
		return false;
	}

	public static void Delete(string identifier)
	{
	}

	public static void Delete(string identifier, ES2Settings settings)
	{
		ES2Settings settings2 = settings.Clone(identifier);
		ES2File.Delete(settings2);
	}

	public static void DeleteDefaultFolder()
	{
	}

	public static void Rename(string identifier, string newIdentifier)
	{
	}

	public static void Rename(string identifier, string newIdentifier, ES2Settings settings)
	{
		ES2Settings settings2 = settings.Clone(identifier);
		ES2Settings newSettings = settings.Clone(newIdentifier);
		ES2File.Rename(settings2, newSettings);
	}

	public static string[] GetFiles(string identifier)
	{
		return null;
	}

	public static string[] GetFiles(string identifier, ES2Settings settings)
	{
		if (settings != null)
		{
			ES2Settings settings2 = settings.Clone(identifier);
			return ES2File.GetFiles(settings2);
		}
		return (string[])(object)new NullReferenceException();
	}

	public static string[] GetFiles(string identifier, string extension)
	{
		return null;
	}

	public static string[] GetFolders(string identifier)
	{
		return null;
	}

	public static string[] GetFolders(string identifier, ES2Settings settings)
	{
		if (settings != null)
		{
			ES2Settings settings2 = settings.Clone(identifier);
			return ES2File.GetFolders(settings2);
		}
		return (string[])(object)new NullReferenceException();
	}

	public static string[] GetTags(string identifier)
	{
		return null;
	}

	public static string[] GetTags(string identifier, ES2Settings settings)
	{
		if (settings != null)
		{
			ES2Settings settings2 = settings.Clone(identifier);
			return ES2File.GetTags(settings2);
		}
		return (string[])(object)new NullReferenceException();
	}
}
