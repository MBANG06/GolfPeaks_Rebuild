using System;
using System.ComponentModel;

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
		return (Key)0;
	}

	public static Key[] KeysFromES2Type(ES2Type type)
	{
		return null;
	}

	public static Key[] KeysFromES2Type(ES2Type type, Key collectionType)
	{
		return null;
	}

	public static Key[] KeysFromES2Type(ES2Type keyType, ES2Type valueType, Key collectionType)
	{
		return null;
	}

	public static Key GetCollectionType(Type type)
	{
		return (Key)0;
	}
}
