using System;using System.Collections.Generic;using ES3Internal;using UnityEngine;namespace ES3Types
{
	public class ES3Type_ES3PrefabInternal : ES3Type
	{
		public static ES3Type Instance;

		public override void Write(object obj, ES3Writer writer)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}
	}
}
