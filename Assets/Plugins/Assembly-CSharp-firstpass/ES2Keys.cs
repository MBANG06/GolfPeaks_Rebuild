using System;
using System.ComponentModel;
using System.Collections.Generic;
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ES2Keys
{
	public enum Key : byte
	{
		_NativeArray = 81,
		_Dictionary = 82,
		_List = 83,
		_HashSet = 84,
		_Queue = 85,
		_Stack = 86,
		_Obfuscate = 121,
		_Size = 122,
		_Terminator = 123,
		_Null = 124,
		_Settings = 125,
		_Tag = 126,
		_Encrypt = 127
	}

	public static string TypeFromKeys(Key collection, Key value, Key key)
	{
		return null;
	}

	public static Key[] KeysFromType(Key collectionType, Key valueType, Key keyType)
	{
		return null;
	}

	public static Key KeyFromES2Type(ES2Type type)
	{
		return (Key)(type?.key ?? 124);
	}

	public static Key[] KeysFromES2Type(ES2Type type)
	{
		Key valueType = (Key)(type?.key ?? 124);
		return KeysFromType(Key._Null, valueType, Key._Null);
	}

	public static Key[] KeysFromES2Type(ES2Type type, Key collectionType)
	{
		Key valueType = (Key)(type?.key ?? 124);
		return KeysFromType(collectionType, valueType, Key._Null);
	}

	public static Key[] KeysFromES2Type(ES2Type keyType, ES2Type valueType, Key collectionType)
	{
		//IL_0088: Expected Obj, but got I4
		byte b;
		byte b2;
		if (valueType != null)
		{
			b = valueType.key;
			bool flag = keyType == null;
			b2 = valueType.key;
			if (!flag)
			{
				goto IL_0054;
			}
		}
		else
		{
			bool flag2 = keyType == null;
			object obj = !flag2;
			b = 124;
			b2 = 124;
			if (obj != null)
			{
				goto IL_0054;
			}
		}
		Key keyType2 = Key._Null;
		Key valueType2 = (Key)b2;
		goto IL_00be;
		IL_00be:
		return KeysFromType(collectionType, valueType2, keyType2);
		IL_0054:
		keyType2 = (Key)keyType.key;
		valueType2 = (Key)b;
		goto IL_00be;
	}

	public static Key GetCollectionType(Type type)
	{
		return (Key)0;
	}
}
