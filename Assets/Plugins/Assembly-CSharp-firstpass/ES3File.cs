using System;
using System.Collections.Generic;
using ES3Internal;

public class ES3File
{
	public ES3Settings settings;

	private Dictionary<string, ES3Data> cache;

	private bool syncWithFile;

	public ES3File()
	{
	}

	public ES3File(string filePath)
	{
	}

	public ES3File(string filePath, ES3Settings settings)
	{
	}

	public ES3File(ES3Settings settings)
	{
	}

	public ES3File(bool syncWithFile)
	{
	}

	public ES3File(string filePath, bool syncWithFile)
	{
	}

	public ES3File(string filePath, ES3Settings settings, bool syncWithFile)
	{
	}

	public ES3File(ES3Settings settings, bool syncWithFile)
	{
	}

	public ES3File(byte[] bytes)
	{
	}

	public ES3File(byte[] bytes, ES3Settings settings)
	{
	}

	public void Sync()
	{
	}

	public void Sync(string filePath)
	{
	}

	public void Sync(string filePath, ES3Settings settings)
	{
	}

	public void Sync(ES3Settings settings)
	{
	}

	public void Clear()
	{
	}

	public string[] GetKeys()
	{
		return null;
	}

	public void Save<T>(string key, object value)
	{
	}

	public void SaveRaw(byte[] bytes)
	{
	}

	public void SaveRaw(byte[] bytes, ES3Settings settings)
	{
	}

	public T Load<T>(string key)
	{
		return default;
	}

	public T Load<T>(string key, T defaultValue)
	{
		return default;
	}

	public void LoadInto<T>(string key, T obj) where T : class
	{
	}

	public byte[] LoadRawBytes()
	{
		return null;
	}

	public string LoadRawString()
	{
		return null;
	}

	public void DeleteKey(string key)
	{
	}

	public bool KeyExists(string key)
	{
		return false;
	}

	public int Size()
	{
		return 0;
	}

	public Type GetKeyType(string key)
	{
		return null;
	}
}
