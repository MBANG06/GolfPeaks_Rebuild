using System;
using System.Collections.Generic;using System.Runtime.CompilerServices;using ES3Internal;
namespace ES3Types
{
	public class ES32DArrayType : ES3CollectionType
	{
		public ES32DArrayType(Type type)
			: base(type)
		{
		}

		public override void Write(object obj, ES3Writer writer, ES3.ReferenceMode unityObjectType)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}

		public override object Read(ES3Reader reader)
		{
			return null;
		}
	}
}
