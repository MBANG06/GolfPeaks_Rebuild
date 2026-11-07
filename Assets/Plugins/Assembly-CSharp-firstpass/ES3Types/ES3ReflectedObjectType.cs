using System;
using ES3Internal;
namespace ES3Types
{
	internal class ES3ReflectedObjectType : ES3ObjectType
	{
		public ES3ReflectedObjectType(Type type)
			: base(type)
		{
			base.type = type;
			isValueType = false;
			isReflectedType = true;
			GetMembers(safe: true, null);
		}

		protected override void WriteObject(object obj, ES3Writer writer)
		{
			WriteProperties(obj, writer);
		}

		protected override object ReadObject<T>(ES3Reader reader)
		{
			object obj = ES3Reflection.CreateInstance(type);
			object obj2 = ReadProperties(reader, obj);
			return obj;
		}

		protected override void ReadObject<T>(ES3Reader reader, object obj)
		{
			object obj2 = ReadProperties(reader, obj);
		}
	}
}
