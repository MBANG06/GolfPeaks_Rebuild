using System;
using UnityEngine;

namespace ES3Types
{
	public abstract class ES3ComponentType : ES3ObjectType
	{
		protected const string gameObjectPropertyName = "goID";

		public ES3ComponentType(Type type)
			: base(null)
		{
		}

		protected abstract void WriteComponent(object obj, ES3Writer writer);

		protected abstract void ReadComponent<T>(ES3Reader reader, object obj);

		protected override void WriteObject(object obj, ES3Writer writer)
		{
		}

		protected override void ReadObject<T>(ES3Reader reader, object obj)
		{
		}

		protected override object ReadObject<T>(ES3Reader reader)
		{
			return null;
		}

		private static Component GetOrAddComponent(GameObject go, Type type)
		{
			return null;
		}

		public static Component CreateComponent(Type type)
		{
			return null;
		}

		public static Component GetOrCreateComponentIfNotExists(GameObject go, Type type)
		{
			return null;
		}
	}
}
