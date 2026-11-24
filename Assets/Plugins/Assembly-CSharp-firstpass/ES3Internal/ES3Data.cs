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
			this.type = ((object)type != null) ? ES3TypeMgr.GetOrCreateES3Type(type) : null;
			this.bytes = bytes;
		}

		public ES3Data(ES3Type type, byte[] bytes)
		{
			this.type = type;
			this.bytes = bytes;
		}
	}
}
