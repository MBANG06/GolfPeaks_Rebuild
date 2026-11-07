using System;
using System.ComponentModel;
using UnityEngine;

[EditorBrowsable(EditorBrowsableState.Never)]
public abstract class ES2Type
{
	public byte key= byte.MaxValue;

	public int hash;

	public Type type;

	public ES2Type(Type type)
	{
		this.type = type;
		int num = GetHash(type);
		hash = num;
	}

	public abstract void Write(object data, ES2Writer writer);

	public virtual object Read(ES2Reader reader)
	{
		return null;
	}

	public virtual void Read(ES2Reader reader, object c)
	{
	}

	public virtual void Read(ES2Reader reader, UnityEngine.Component c)
	{
	}

	public static T GetOrCreate<T>() where T : UnityEngine.Component
	{
		return null;
	}

	public static int GetHash(Type type)
	{
		return 0;
	}

	public static int GetHash(string value)
	{
		return 0;
	}
}
