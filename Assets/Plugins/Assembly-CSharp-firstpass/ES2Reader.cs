using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using UnityEngine;
using System.Runtime.CompilerServices;using MoodkieSecurity;
public class ES2Reader : IDisposable
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Stream stream;

	public ES2Settings settings;

	[EditorBrowsable(EditorBrowsableState.Never)]
	private ES2CachedFile cachedFile;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Tag currentTag;

	public BinaryReader reader;

	public int Length 	=> 0;
	public T Read<T>(ES2Type es2type)
	{
		return default;
	}

	public void Read<T>(ES2Type es2type, T c) where T : class
	{
	}

	public T[] ReadArray<T>(ES2Type type)
	{
		return null;
	}

	public void ReadArray<T>(ES2Type type, T[] c) where T : class
	{
	}

	public T[,] Read2DArray<T>(ES2Type type)
	{
		return null;
	}

	public T[,,] Read3DArray<T>(ES2Type type)
	{
		return null;
	}

	public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>(ES2Type keyType, ES2Type valueType)
	{
		return null;
	}

	public List<T> ReadList<T>(ES2Type type)
	{
		return null;
	}

	public void ReadList<T>(ES2Type type, List<T> c) where T : class
	{
		ES2Settings eS2Settings = settings;
		if (~(eS2Settings.encrypt ? 1u : 0u) == 0)
		{
			ReadEncryptedList(type, c);
			return;
		}
		byte b = reader.ReadByte();
		int num = reader.ReadInt32();
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				object c2 = ((List<object>)(object)c)[num2];
				Read(type, (T)c2);
				num2++;
			}
			while (num != num2);
		}
	}

	public HashSet<T> ReadHashSet<T>(ES2Type type)
	{
		return null;
	}

	public Queue<T> ReadQueue<T>(ES2Type type)
	{
		return null;
	}

	public Stack<T> ReadStack<T>(ES2Type type)
	{
		return null;
	}

	public Array ReadSystemArray(ES2Type type)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ICollection ReadICollection(Type collectionType, ES2Type type)
	{
		return null;
	}

	public IDictionary ReadIDictionary(Type dictionaryType, ES2Type keyType, ES2Type valueType)
	{
		return null;
	}

	private T ReadEncrypted<T>(ES2Type type)
	{
		return default;
	}

	private void ReadEncrypted<T>(ES2Type type, T c) where T : class
	{
	}

	private T[] ReadEncryptedArray<T>(ES2Type type)
	{
		return null;
	}

	private void ReadEncryptedArray<T>(ES2Type type, T[] c) where T : class
	{
	}

	private T[,] ReadEncrypted2DArray<T>(ES2Type type)
	{
		return null;
	}

	private T[,,] ReadEncrypted3DArray<T>(ES2Type type)
	{
		return null;
	}

	private Dictionary<TKey, TValue> ReadEncryptedDictionary<TKey, TValue>(ES2Type keyType, ES2Type valueType)
	{
		return null;
	}

	private List<T> ReadEncryptedList<T>(ES2Type type)
	{
		return null;
	}

	private void ReadEncryptedList<T>(ES2Type type, List<T> c) where T : class
	{
	}

	private HashSet<T> ReadEncryptedHashSet<T>(ES2Type type)
	{
		return null;
	}

	private Queue<T> ReadEncryptedQueue<T>(ES2Type type)
	{
		return null;
	}

	private Stack<T> ReadEncryptedStack<T>(ES2Type type)
	{
		return null;
	}

	private Array ReadEncryptedSystemArray(ES2Type type)
	{
		return null;
	}

	private ICollection ReadEncryptedICollection(Type collectionType, ES2Type type)
	{
		return null;
	}

	private IDictionary ReadEncryptedIDictionary(Type dictionaryType, ES2Type keyType, ES2Type valueType)
	{
		return null;
	}

	protected void ProcessHeader(ES2Keys.Key expectedCollectionType, ES2Type expectedValue, ES2Type expectedKey, string tag)
	{
	}

	protected void ProcessHeader(ES2Keys.Key expectedCollectionType, ES2Type expectedValue, ES2Type expectedKey)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Header ReadHeader()
	{
		return default;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool Next()
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Skip()
	{
	}

	protected bool WriteBytesBeforeTag(string tag, ES2Writer writer)
	{
		return false;
	}

	protected bool WriteRemainingBytes(ES2Writer writer)
	{
		return false;
	}

	protected bool WriteBytesBeforeTagLowMemory(string tag, ES2Writer writer)
	{
		return false;
	}

	protected bool WriteRemainingBytesLowMemory(ES2Writer writer)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool RenameTag(string oldTag, string newTag, ES2Writer writer)
	{
		return false;
	}

	protected bool DeleteTag(string tag, ES2Writer writer)
	{
		return false;
	}

	protected void WriteCurrentTag(ES2Writer writer)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool DeleteTags(ICollection<string> tags, ES2Writer writer)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public string[] GetTags()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public byte[] ReadMeshSettings()
	{
		return null;
	}

	private byte[] GetDecryptedBytes()
	{
		return null;
	}

	private ES2Reader GetEncryptedReader()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Reset()
	{
	}

	public void Dispose()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void CacheFile()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool ScanToTag(string tag)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool ScanToTag()
	{
		return false;
	}

	public bool TagExists(string tag)
	{
		bool result = ScanToTag(tag);
		Reset();
		return result;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool TagExists()
	{
		return false;
	}

	public byte[] ReadRaw()
	{
		//IL_005d: Expected I4, but got I8
		ES2Stream eS2Stream = stream;
		if (stream != null && eS2Stream.stream != null)
		{
			int count = (int)eS2Stream.stream.Length;
			return stream.ReadBytes(count);
		}
		return (byte[])(object)new NullReferenceException();
	}

	public T Read<T>()
	{
		return default;
	}

	public void Read<T>(T c) where T : class
	{
	}

	public T[] ReadArray<T>()
	{
		return null;
	}

	public void ReadArray<T>(T[] c) where T : class
	{
	}

	public T[,] Read2DArray<T>()
	{
		return null;
	}

	public T[,,] Read3DArray<T>()
	{
		return null;
	}

	public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>()
	{
		return null;
	}

	public List<T> ReadList<T>()
	{
		return null;
	}

	public void ReadList<T>(List<T> c) where T : class
	{
	}

	public HashSet<T> ReadHashSet<T>()
	{
		return null;
	}

	public Queue<T> ReadQueue<T>()
	{
		return null;
	}

	public Stack<T> ReadStack<T>()
	{
		return null;
	}

	public T Read<T>(string tag)
	{
		return default;
	}

	public void Read<T>(string tag, T c) where T : class
	{
	}

	public T[] ReadArray<T>(string tag)
	{
		return null;
	}

	public void ReadArray<T>(string tag, T[] c) where T : class
	{
	}

	public T[,] Read2DArray<T>(string tag)
	{
		return null;
	}

	public T[,,] Read3DArray<T>(string tag)
	{
		return null;
	}

	public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>(string tag)
	{
		return null;
	}

	public List<T> ReadList<T>(string tag)
	{
		return null;
	}

	public void ReadList<T>(string tag, List<T> c) where T : class
	{
	}

	public HashSet<T> ReadHashSet<T>(string tag)
	{
		return null;
	}

	public Queue<T> ReadQueue<T>(string tag)
	{
		return null;
	}

	public Stack<T> ReadStack<T>(string tag)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Data ReadAll()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public object ReadObject()
	{
		return null;
	}

	public void ReadObject(object obj)
	{
	}

	public object ReadObject(string tag)
	{
		int length = Length;
		if (length >= 1)
		{
			Reset();
			if (ScanToTag(tag))
			{
				return ReadObject();
			}
		}
		return null;
	}

	public void ReadObject(string tag, object obj)
	{
		int length = Length;
		if (length >= 1)
		{
			Reset();
			if (ScanToTag(tag))
			{
				ReadObject(obj);
			}
		}
	}

	public void ReadComponent(GameObject go)
	{
	}

	public void ReadComponent(string tag, GameObject go)
	{
		int length = Length;
		if (length >= 1)
		{
			Reset();
			if (ScanToTag(tag))
			{
				ReadComponent(go);
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Dictionary<string, ES2Header> ReadAllHeaders()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public T ReadProperty<T>()
	{
		return default;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public T ReadProperty<T>(T obj) where T : class
	{
		bool flag = stream == null;
		T val = obj;
		if (!flag)
		{
			long position = stream.Position;
			bool flag2 = reader == null;
			val = null;
			if (!flag2)
			{
				int num = reader.ReadInt32();
				Read(obj);
				return obj;
			}
		}
		throw new NullReferenceException();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public T[] ReadPropertyArray<T>()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public T[] ReadPropertyArray<T>(T[] obj) where T : class
	{
		bool flag = stream == null;
		T[] array = obj;
		if (!flag)
		{
			long position = stream.Position;
			bool flag2 = reader == null;
			array = null;
			if (!flag2)
			{
				int num = reader.ReadInt32();
				ReadArray(obj);
				return obj;
			}
		}
		throw new NullReferenceException();
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public T[,] ReadProperty2DArray<T>()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public T[,,] ReadProperty3DArray<T>()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public List<T> ReadPropertyList<T>()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Queue<T> ReadPropertyQueue<T>()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Stack<T> ReadPropertyStack<T>()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Dictionary<TKey, TValue> ReadPropertyDictionary<TKey, TValue>()
	{
		return null;
	}

	private static int[] GetMultidimensionalIndices(Array a, int idx)
	{
		return null;
	}

	public static ES2Reader Create(string identifier)
	{
		return null;
	}

	public static ES2Reader Create(string identifier, ES2Settings settings)
	{
		if (settings != null)
		{
			ES2Settings eS2Settings = settings.Clone(identifier);
			return Create(eS2Settings);
		}
		return (ES2Reader)(object)new NullReferenceException();
	}

	public static ES2Reader Create(ES2Settings settings)
	{
		return null;
	}

	public static ES2Reader Create(byte[] bytes, ES2Settings settings)
	{
		return null;
	}

	public ES2Reader(ES2Settings settings)
	{
	}

	public ES2Reader(byte[] bytes, ES2Settings settings)
	{
	}
}
