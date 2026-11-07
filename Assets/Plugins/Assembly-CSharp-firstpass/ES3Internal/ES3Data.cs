using System;
using ES3Types;

namespace ES3Internal
{
	public struct ES3Data
	{
		public ES3Type type;

		public byte[] bytes;

		public ES3Data(Type type, byte[] bytes)
		{
			//IL_002d: Expected Obj, but got I4
			bool flag = type == null;
			bool flag2 = !flag;
			object obj = !flag2;
			ES3Type eS3Type = null;
			if (obj == null)
			{
				eS3Type = ES3TypeMgr.GetOrCreateES3Type(type);
			}
			this.type = eS3Type;
			this.bytes = bytes;
		}

		public ES3Data(ES3Type type, byte[] bytes)
		{
			this.type = type;
			this.bytes = bytes;
		}
	}
}
