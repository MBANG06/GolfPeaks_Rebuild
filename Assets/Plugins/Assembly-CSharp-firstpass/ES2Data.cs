using System.Collections.Generic;
using System;using System.Runtime.CompilerServices;using UnityEngine;
public class ES2Data
{
	public Dictionary<string, object> loadedData;

	public void Add(string tag, object value)
	{
		((Dictionary<object, object>)(object)loadedData)[(object)tag] = value;
	}

	public bool TagExists(string tag)
	{
		return false;
	}

	public string[] GetTags()
	{
		return null;
	}

	public T Load<T>(string tag)
	{
		return default;
	}

	public T[] LoadArray<T>(string tag)
	{
		return null;
	}

	public T[,] Load2DArray<T>(string tag)
	{
		return null;
	}

	public T[,,] Load3DArray<T>(string tag)
	{
		return null;
	}

	public Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string tag)
	{
		return null;
	}

	public List<T> LoadList<T>(string tag)
	{
		return null;
	}

	public HashSet<T> LoadHashSet<T>(string tag)
	{
		return null;
	}

	public Queue<T> LoadQueue<T>(string tag)
	{
		return null;
	}

	public Stack<T> LoadStack<T>(string tag)
	{
		return null;
	}
}
