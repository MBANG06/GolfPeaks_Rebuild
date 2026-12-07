using System;
using System.Collections;using ES3Internal;using UnityEngine;
namespace ES3Types
{
	public abstract class ES3ScriptableObjectType : ES3ObjectType
	{
		public ES3ScriptableObjectType(Type type)
			: base(type)
		{
		}

		protected abstract void WriteScriptableObject(object obj, ES3Writer writer);

		protected abstract void ReadScriptableObject<T>(ES3Reader reader, object obj);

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
	}
}
