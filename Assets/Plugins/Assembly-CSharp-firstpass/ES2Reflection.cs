using System;
using System.Collections;using System.Reflection;
public static class ES2Reflection
{
	public static bool SetValue(object obj, string name, object value, bool isProperty = false)
	{
		return false;
	}

	public static object GetValue(object obj, string name, bool isProperty = false)
	{
		return null;
	}

	public static bool IsAssignableFrom(Type a, Type b)
	{
		return false;
	}

	public static bool IsGenericType(Type type)
	{
		return false;
	}

	public static Type[] GetGenericArguments(Type type)
	{
		return null;
	}

	public static object CreateGenericInstance(Type type, Type genericType)
	{
		return null;
	}

	public static object CreateGenericInstance(Type type, Type genericType, Type genericType2)
	{
		return null;
	}

	public static bool IsCollectionType(Type type)
	{
		return false;
	}
}
