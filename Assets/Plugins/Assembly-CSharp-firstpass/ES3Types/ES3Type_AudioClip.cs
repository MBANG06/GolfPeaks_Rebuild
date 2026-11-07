using System;using System.Collections;using UnityEngine;namespace ES3Types
{
	[ES3Properties(new string[] { "name", "samples", "channels", "frequency", "sampleData" })]
	public class ES3Type_AudioClip : ES3ObjectType
	{
		public static ES3Type Instance;

		public ES3Type_AudioClip()
			: base(null)
		{
		}

		protected override void WriteObject(object obj, ES3Writer writer)
		{
		}

		protected override object ReadObject<T>(ES3Reader reader)
		{
			return null;
		}
	}
}
