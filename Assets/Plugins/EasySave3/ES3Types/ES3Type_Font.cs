using System;using UnityEngine;namespace ES3Types
{
	[ES3Properties(new string[] { "material", "name" })]
	public class ES3Type_Font : ES3Type
	{
		public static ES3Type Instance;

		public override void Write(object obj, ES3Writer writer)
		{
		}

		public override void ReadInto<T>(ES3Reader reader, object obj)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}
	}
}
