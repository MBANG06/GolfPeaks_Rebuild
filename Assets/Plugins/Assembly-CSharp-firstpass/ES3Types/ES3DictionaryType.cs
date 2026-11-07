using System;
using System.Collections.Generic;
using ES3Internal;
using System.Runtime.CompilerServices;
namespace ES3Types
{
	public class ES3DictionaryType : ES3Type
	{
		public ES3Type keyType;

		public ES3Type valueType;

		protected ES3Reflection.ES3ReflectedMethod readMethod;

		protected ES3Reflection.ES3ReflectedMethod readIntoMethod;

		public ES3DictionaryType(Type type)
		{
		}

		public override void Write(object obj, ES3Writer writer)
		{
			ES3Settings settings = writer.settings;
			Write(obj, writer, settings.memberReferenceMode);
		}

		public void Write(object obj, ES3Writer writer, ES3.ReferenceMode memberReferenceMode)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}

		public override void ReadInto<T>(ES3Reader reader, object obj)
		{
		}

		public Dictionary<TKey, TVal> ReadKVP<TKey, TVal>(ES3Reader reader)
		{
			return null;
		}

		public void ReadKVP<TKey, TVal>(ES3Reader reader, object obj)
		{
		}

		public object Read(ES3Reader reader)
		{
			return null;
		}

		public void ReadInto(ES3Reader reader, object obj)
		{
		}
	}
}
