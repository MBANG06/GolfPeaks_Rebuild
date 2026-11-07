using System;
using ES3Internal;
namespace ES3Types
{
	internal class ES3ReflectedScriptableObjectType : ES3ScriptableObjectType
	{
		public ES3ReflectedScriptableObjectType(Type type)
			: base(type)
		{
			base.type = type;
			isValueType = false;
			isReflectedType = true;
			GetMembers(safe: true, null);
		}

		protected override void WriteScriptableObject(object obj, ES3Writer writer)
		{
			WriteProperties(obj, writer);
		}

		protected override void ReadScriptableObject<T>(ES3Reader reader, object obj)
		{
			object obj2 = ReadProperties(reader, obj);
		}
	}
}
