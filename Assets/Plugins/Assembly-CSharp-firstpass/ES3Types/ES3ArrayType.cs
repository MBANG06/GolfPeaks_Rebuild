using System;

namespace ES3Types
{
	public class ES3ArrayType : ES3CollectionType
	{
		public ES3ArrayType(Type type)
			: base(null)
		{
		}

		public ES3ArrayType(Type type, ES3Type elementType)
			: base(null)
		{
		}

		public override void Write(object obj, ES3Writer writer, ES3.ReferenceMode memberReferenceMode)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}

		public override void ReadInto<T>(ES3Reader reader, object obj)
		{
		}

		public override object Read(ES3Reader reader)
		{
			return null;
		}

		public override void ReadInto(ES3Reader reader, object obj)
		{
		}
	}
}
