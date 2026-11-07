using System;
using System.Collections.Generic;using ES3Internal;
namespace ES3Types
{
	public class ES3QueueType : ES3CollectionType
	{
		public ES3QueueType(Type type)
			: base(type)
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
