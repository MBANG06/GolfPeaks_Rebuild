using System;
using ES3Internal;
namespace ES3Types
{
	internal class ES3ReflectedUnityObjectType : ES3UnityObjectType
	{
		public ES3ReflectedUnityObjectType(Type type)
			: base(type)
		{
			isValueType = false;
			isUnityObject = true;
			GetMembers(safe: true, null);
		}

		protected override void WriteUnityObject(object obj, ES3Writer writer)
		{
			WriteProperties(obj, writer);
		}

		protected override object ReadUnityObject<T>(ES3Reader reader)
		{
			object obj = ES3Reflection.CreateInstance(type);
			object obj2 = ReadProperties(reader, obj);
			return obj;
		}

		protected override void ReadUnityObject<T>(ES3Reader reader, object obj)
		{
			object obj2 = ReadProperties(reader, obj);
		}
	}
}
