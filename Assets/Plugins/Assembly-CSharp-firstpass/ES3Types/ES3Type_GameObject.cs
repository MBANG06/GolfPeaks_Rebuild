using System.Collections.Generic;
using UnityEngine;
using System;using System.Collections;using System.Runtime.CompilerServices;using ES3Internal;
namespace ES3Types
{
	[ES3Properties(new string[] { "layer", "isStatic", "tag", "name", "hideFlags", "children", "components" })]
	public class ES3Type_GameObject : ES3Type
	{
		private const string prefabPropertyName = "es3Prefab";

		private const string transformPropertyName = "transformID";

		public static ES3Type Instance;

		public override void Write(object obj, ES3Writer writer)
		{
		}

		public override object Read<T>(ES3Reader reader)
		{
			return null;
		}

		public override void ReadInto<T>(ES3Reader reader, object obj)
		{
		}

		public static List<GameObject> GetChildren(GameObject go)
		{
			return null;
		}
	}
}
