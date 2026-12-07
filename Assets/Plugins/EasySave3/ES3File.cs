using System;
using System.Collections.Generic;
using System.Text;
using ES3Internal;

public class ES3File
{
	public ES3Settings settings;

	private Dictionary<string, ES3Data> cache;

	private bool syncWithFile;

	internal bool InternalSyncWithFile
	{
		get
		{
			return syncWithFile;
		}
	}

	internal bool UsesCache(Dictionary<string, ES3Data> otherCache)
	{
		return object.ReferenceEquals(cache, otherCache);
	}

	public ES3File()
		: this(new ES3Settings(), true)
	{
	}

	public ES3File(string filePath)
		: this(new ES3Settings(filePath), true)
	{
	}

	public ES3File(string filePath, ES3Settings settings)
		: this(new ES3Settings(filePath, settings), true)
	{
	}

	public ES3File(ES3Settings settings)
		: this(settings, true)
	{
	}

	public ES3File(bool syncWithFile)
		: this(new ES3Settings(), syncWithFile)
	{
	}

	public ES3File(string filePath, bool syncWithFile)
		: this(new ES3Settings(filePath), syncWithFile)
	{
	}

	public ES3File(string filePath, ES3Settings settings, bool syncWithFile)
		: this(new ES3Settings(filePath, settings), syncWithFile)
	{
	}

	public ES3File(ES3Settings settings, bool syncWithFile)
	{
		this.settings = settings ?? new ES3Settings();
		this.syncWithFile = syncWithFile;
		cache = new Dictionary<string, ES3Data>(StringComparer.Ordinal);
		if (syncWithFile)
		{
			ES3Storage.RegisterActiveFile(this);
			Dictionary<string, ES3Data> loaded = ES3Storage.LoadAllEntries(this.settings);
			foreach (KeyValuePair<string, ES3Data> kvp in loaded)
			{
				cache[kvp.Key] = kvp.Value;
			}
		}
	}

	public ES3File(byte[] bytes)
		: this(bytes, new ES3Settings())
	{
	}

	public ES3File(byte[] bytes, ES3Settings settings)
	{
		this.settings = settings ?? new ES3Settings();
		syncWithFile = false;
		cache = new Dictionary<string, ES3Data>(StringComparer.Ordinal);
		SaveRaw(bytes, this.settings);
	}

	internal void InternalSetEntry(string key, ES3Data data)
	{
		if (key != null)
		{
			cache[key] = data;
		}
	}

	internal void InternalRemoveKey(string key)
	{
		if (key != null)
		{
			cache.Remove(key);
		}
	}

	internal void InternalClear()
	{
		cache.Clear();
	}

	internal void InternalReplaceAll(Dictionary<string, ES3Data> entries)
	{
		cache.Clear();
		if (entries == null)
		{
			return;
		}
		foreach (KeyValuePair<string, ES3Data> kvp in entries)
		{
			cache[kvp.Key] = kvp.Value;
		}
	}

	public void Sync()
	{
		Sync(settings);
	}

	public void Sync(string filePath)
	{
		Sync(new ES3Settings(filePath, settings));
	}

	public void Sync(string filePath, ES3Settings settings)
	{
		Sync(new ES3Settings(filePath, settings));
	}

	public void Sync(ES3Settings settings)
	{
		ES3Settings target = settings ?? this.settings ?? new ES3Settings();
		ES3Storage.SyncCache(target, cache, syncWithFile);
	}

	public void Clear()
	{
		cache.Clear();
	}

	public string[] GetKeys()
	{
		if (cache == null || cache.Count == 0)
		{
			return new string[0];
		}
		string[] keys = new string[cache.Count];
		cache.Keys.CopyTo(keys, 0);
		return keys;
	}

	public void Save<T>(string key, object value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		cache[key] = ES3Storage.EncodeEntry<T>(value);
	}

	public void SaveRaw(byte[] bytes)
	{
		SaveRaw(bytes, settings);
	}

	public void SaveRaw(byte[] bytes, ES3Settings settings)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return;
		}
		ES3Settings target = settings ?? this.settings ?? new ES3Settings();
		Dictionary<string, ES3Data> parsed = ES3Storage.ParseEntries(bytes, target.encoding);
		foreach (KeyValuePair<string, ES3Data> kvp in parsed)
		{
			cache[kvp.Key] = kvp.Value;
		}
	}

	public T Load<T>(string key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		ES3Data data;
		if (!cache.TryGetValue(key, out data))
		{
			throw new KeyNotFoundException("Key \"" + key + "\" was not found in this ES3File.");
		}
		return ES3Storage.DecodeEntry<T>(data);
	}

	public T Load<T>(string key, T defaultValue)
	{
		if (key == null)
		{
			return defaultValue;
		}
		ES3Data data;
		if (!cache.TryGetValue(key, out data))
		{
			return defaultValue;
		}
		return ES3Storage.DecodeEntry<T>(data, defaultValue);
	}

	public void LoadInto<T>(string key, T obj) where T : class
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		ES3Data data;
		if (!cache.TryGetValue(key, out data))
		{
			throw new KeyNotFoundException("Key \"" + key + "\" was not found in this ES3File.");
		}
		ES3Storage.DecodeEntryInto<T>(data, obj);
	}

	public byte[] LoadRawBytes()
	{
		ES3Settings target = settings ?? new ES3Settings();
		Encoding enc = ES3Storage.GetWriteEncoding(target);
		return enc.GetBytes(LoadRawString());
	}

	public string LoadRawString()
	{
		return ES3Storage.SerializeDocument(cache);
	}

	public void DeleteKey(string key)
	{
		if (key != null)
		{
			cache.Remove(key);
		}
	}

	public bool KeyExists(string key)
	{
		return key != null && cache.ContainsKey(key);
	}

	public int Size()
	{
		int total = 0;
		foreach (KeyValuePair<string, ES3Data> kvp in cache)
		{
			if (kvp.Value.bytes != null)
			{
				total += kvp.Value.bytes.Length;
			}
		}
		return total;
	}

	public Type GetKeyType(string key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		ES3Data data;
		if (!cache.TryGetValue(key, out data))
		{
			throw new KeyNotFoundException("Key \"" + key + "\" was not found in this ES3File.");
		}
		return ES3Storage.DecodeEntryType(data);
	}
}
