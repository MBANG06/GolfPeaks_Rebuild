using System;
using System.ComponentModel;
using ES3Internal;
using System.Collections;
namespace ES3Types
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class ES3Type
	{
		public const string typeFieldName = "__type";

		public ES3Member[] members;

		public Type type;

		public bool isPrimitive;

		public bool isValueType;

		public bool isCollection;

		public bool isDictionary;

		public bool isUnityObject;

		public bool isReflectedType;

		protected ES3Type()
		{
		}

		protected ES3Type(Type type)
		{
			this.type = type;
			isValueType = ES3Reflection.IsValueType(type);
		}

		public abstract void Write(object obj, ES3Writer writer);

		public abstract object Read<T>(ES3Reader reader);

		public virtual void ReadInto<T>(ES3Reader reader, object obj)
		{
		}

		protected bool WriteUsingDerivedType(object obj, ES3Writer writer)
		{
			return false;
		}

		protected void ReadUsingDerivedType<T>(ES3Reader reader, object obj)
		{
		}

		internal string ReadPropertyName(ES3Reader reader)
		{
			return null;
		}

		protected void WriteProperties(object obj, ES3Writer writer)
		{
		}

		protected object ReadProperties(ES3Reader reader, object obj)
		{
			return null;
		}

		protected void GetMembers(bool safe)
		{
			GetMembers(safe, null);
		}

		protected void GetMembers(bool safe, string[] memberNames)
		{
		}
	}
}
