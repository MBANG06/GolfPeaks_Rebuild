using System;
using System.Collections.Generic;
using System.ComponentModel;
using ES3Types;
using System.Runtime.CompilerServices;
namespace ES3Internal
{
	public static class ES3TypeMgr
	{
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static Dictionary<Type, ES3Type> types;

		public static ES3Type GetOrCreateES3Type(Type type, bool throwException = true)
		{
			return null;
		}

		public static ES3Type GetES3Type(Type type)
		{
			return null;
		}

		internal static void Add(Type type, ES3Type es3Type)
		{
		}

		internal static ES3Type CreateES3Type(Type type, bool throwException = true)
		{
			return null;
		}

		internal static void Init()
		{
		}
	}
}
