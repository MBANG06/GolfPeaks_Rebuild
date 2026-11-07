using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ES2TypeManager
{
	public static Dictionary<Type, ES2Type> types;

	private static ES2Type cachedType;

	public static void AddES2Type(ES2Type es2Type)
	{
	}

	public static ES2Type GetES2Type(Type type)
	{
		return null;
	}

	public static ES2Type GetES2Type(byte key)
	{
		return null;
	}

	public static ES2Type GetES2Type(ES2Keys.Key key)
	{
		return GetES2Type((byte)key);
	}

	public static ES2Type GetES2Type(int hash)
	{
		return null;
	}
}
