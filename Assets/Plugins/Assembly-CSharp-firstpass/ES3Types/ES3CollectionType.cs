using System;
using System.Collections.Generic;
using ES3Internal;

namespace ES3Types
{
	public abstract class ES3CollectionType : ES3Type
	{
		public ES3Type elementType;

		protected ES3Reflection.ES3ReflectedMethod readMethod;

		protected ES3Reflection.ES3ReflectedMethod readIntoMethod;

		public abstract void Write(object obj, ES3Writer writer, ES3.ReferenceMode memberReferenceMode);

		public ES3CollectionType(Type type)
			: base(type)
		{
			//IL_007a: Expected Obj, but got I4
			Type[] elementTypes = ES3Reflection.GetElementTypes(type);
			if (elementTypes != null)
			{
				ES3Type eS3Type = (elementType = ES3TypeMgr.GetOrCreateES3Type(elementTypes[0], throwException: false));
				isCollection = true;
				if ((object)(eS3Type != null) == null)
				{
					base.type = null;
				}
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			throw new IndexOutOfRangeException();
		}

		public ES3CollectionType(Type type, ES3Type elementType)
			: base(type)
		{
			this.elementType = elementType;
			isCollection = true;
		}

		public override void Write(object obj, ES3Writer writer)
		{
		}

		protected virtual bool ReadICollection<T>(ES3Reader reader, ICollection<T> collection, ES3Type elementType)
		{
			return false;
		}

		protected virtual void ReadICollectionInto<T>(ES3Reader reader, ICollection<T> collection, ES3Type elementType)
		{
		}

		public virtual object Read(ES3Reader reader)
		{
			return null;
		}

		public virtual void ReadInto(ES3Reader reader, object obj)
		{
		}
	}
}
