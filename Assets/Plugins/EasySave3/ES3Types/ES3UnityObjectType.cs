using System;
using System.Collections;using ES3Internal;using UnityEngine;
namespace ES3Types
{
	public abstract class ES3UnityObjectType : ES3ObjectType
	{
		public ES3UnityObjectType(Type type)
			: base(type)
		{
			isValueType = false;
			isUnityObject = true;
		}

		protected abstract void WriteUnityObject(object obj, ES3Writer writer);

		protected abstract void ReadUnityObject<T>(ES3Reader reader, object obj);

		protected abstract object ReadUnityObject<T>(ES3Reader reader);

		protected override void WriteObject(object obj, ES3Writer writer)
		{
			WriteObject(obj, writer, ES3.ReferenceMode.ByRefAndValue);
		}

		public void WriteObject(object obj, ES3Writer writer, ES3.ReferenceMode mode)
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
