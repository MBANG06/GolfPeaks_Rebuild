using System;
using ES3Internal;
namespace ES3Types
{
	internal class ES3ReflectedComponentType : ES3ComponentType
	{
		public ES3ReflectedComponentType(Type type)
			: base(type)
		{
			base.type = type;
			isValueType = false;
			isReflectedType = true;
			GetMembers(safe: true, null);
		}

		protected override void WriteComponent(object obj, ES3Writer writer)
		{
			WriteProperties(obj, writer);
		}

		protected override void ReadComponent<T>(ES3Reader reader, object obj)
		{
			object obj2 = ReadProperties(reader, obj);
		}
	}
}
