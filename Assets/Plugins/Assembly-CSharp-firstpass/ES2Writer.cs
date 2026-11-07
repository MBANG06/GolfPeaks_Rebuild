using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;using MoodkieSecurity;using UnityEngine;
public class ES2Writer : IDisposable
{
	public ES2Settings settings;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Stream stream;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public HashSet<string> tagsToDelete;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public BinaryWriter writer;

	[EditorBrowsable(EditorBrowsableState.Never)]
	private long lengthPosition;

	public void WriteRaw(byte[] param)
	{
	}

	public void Write<T>(T param)
	{
	}

	public void Write<T>(T[] param)
	{
		Type type = param.GetType();
		Type elementType = type.GetElementType();
		ES2Type eS2Type = ES2TypeManager.GetES2Type(elementType);
		Write(param, eS2Type);
	}

	public void Write<T>(T[,] param)
	{
	}

	public void Write<T>(T[,,] param)
	{
	}

	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param)
	{
	}

	public void Write<T>(List<T> param)
	{
	}

	public void Write<T>(HashSet<T> param)
	{
	}

	public void Write<T>(Queue<T> param)
	{
	}

	public void Write<T>(Stack<T> param)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T[] param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T[,] param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T[,,] param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param, ES2Type keyType, ES2Type valueType)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(List<T> param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(HashSet<T> param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(Queue<T> param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(Stack<T> param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteSystemArray(Array param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteICollection(ICollection param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteIDictionary(IDictionary param, ES2Type keyType, ES2Type valueType)
	{
	}

	private void WriteEncrypted<T>(T param, ES2Type type)
	{
	}

	private void WriteEncrypted<T>(T[] param, ES2Type type)
	{
	}

	private void WriteEncrypted<T>(T[,] param, ES2Type type)
	{
	}

	private void WriteEncrypted<T>(T[,,] param, ES2Type type)
	{
	}

	private void WriteEncrypted<TKey, TValue>(Dictionary<TKey, TValue> param, ES2Type keyType, ES2Type valueType)
	{
	}

	private void WriteEncrypted<T>(List<T> param, ES2Type type)
	{
	}

	private void WriteEncrypted<T>(HashSet<T> param, ES2Type type)
	{
	}

	private void WriteEncrypted<T>(Queue<T> param, ES2Type type)
	{
	}

	private void WriteEncrypted<T>(Stack<T> param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	private void WriteEncryptedSystemArray(Array param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	private void WriteEncryptedICollection(ICollection param, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	private void WriteEncryptedIDictionary(IDictionary param, ES2Type keyType, ES2Type valueType)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteHeader(ES2Keys.Key collectionType, ES2Type valueType, ES2Type keyType)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteHeader(string tag, ES2Keys.Key collectionType, ES2Type valueType, ES2Type keyType)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteLength()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteTerminator()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ES2Writer CreateEncryptedWriter()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public byte[] GetEncryptedBytes(string password)
	{
		return null;
	}

	public void Dispose()
	{
		ES2Dispose.Dispose(writer);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool Rename(string newTag)
	{
		return false;
	}

	public void Write<T>(T param, string tag)
	{
		//IL_0023: Expected Obj, but got VT
		//IL_005b: Expected Obj, but got VT
		Type type = param.GetType();
		ES2Type eS2Type = ES2TypeManager.GetES2Type(type);
		WriteHeader(tag, ES2Keys.Key._Null, eS2Type, null);
		Write((object)param, eS2Type);
		WriteTerminator();
		WriteLength();
		bool flag = ((HashSet<object>)(object)tagsToDelete).Add((object)tag);
	}

	public void Write<T>(T[] param, string tag)
	{
	}

	public void Write<T>(T[,] param, string tag)
	{
	}

	public void Write<T>(T[,,] param, string tag)
	{
	}

	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param, string tag)
	{
	}

	public void Write<T>(List<T> param, string tag)
	{
	}

	public void Write<T>(HashSet<T> param, string tag)
	{
	}

	public void Write<T>(Queue<T> param, string tag)
	{
	}

	public void Write<T>(Stack<T> param, string tag)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T[] param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T[,] param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(T[,,] param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param, string tag, ES2Type keyType, ES2Type valueType)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(List<T> param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(HashSet<T> param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(Queue<T> param, string tag, ES2Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Write<T>(Stack<T> param, string tag, ES2Type type)
	{
	}

	public void WriteProperty<T>(T property)
	{
	}

	public void WriteProperty<T>(T[] property)
	{
	}

	public void WriteProperty<T>(T[,] property)
	{
	}

	public void WriteProperty<T>(T[,,] property)
	{
	}

	public void WriteProperty<T>(List<T> property)
	{
	}

	public void WriteProperty<T>(Queue<T> property)
	{
	}

	public void WriteProperty<T>(Stack<T> property)
	{
	}

	public void WriteProperty<TKey, TValue>(Dictionary<TKey, TValue> property)
	{
	}

	public int WritePropertyPrefix()
	{
		return 0;
	}

	public void WritePropertyLength(int startPosition)
	{
		//IL_0023: Expected I8, but got I4
		//IL_0035: Expected I4, but got I8
		long position = stream.Position;
		stream.Position = startPosition;
		int value = (int)(position - startPosition);
		writer.Write(value);
		stream.Position = position;
	}

	public void Save()
	{
		Save(checkForOverwrite: true);
	}

	public void Save(bool checkForOverwrite)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Save(byte[] bytes)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool Rename(string oldTag, string newTag)
	{
		return false;
	}

	public void Delete(string tag)
	{
		bool flag = ((HashSet<object>)(object)tagsToDelete).Add((object)tag);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool Delete()
	{
		return false;
	}

	private bool Delete(byte[] bytes)
	{
		return false;
	}

	public static ES2Writer Create(string identifier)
	{
		return null;
	}

	public static ES2Writer Create(string identifier, ES2Settings settings)
	{
		if (settings != null)
		{
			ES2Settings eS2Settings = settings.Clone(identifier);
			return Create(eS2Settings);
		}
		return (ES2Writer)(object)new NullReferenceException();
	}

	public static ES2Writer Create(ES2Settings settings)
	{
		return null;
	}

	public ES2Writer(ES2Settings settings)
	{
	}
}
