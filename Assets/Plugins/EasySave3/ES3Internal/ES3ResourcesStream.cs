using System.IO;
using System;using UnityEngine;
namespace ES3Internal
{
	internal class ES3ResourcesStream : MemoryStream
	{
		public bool Exists 		=> false;
		public ES3ResourcesStream(string path)
			: base(GetData(path))
		{
		}

		private static byte[] GetData(string path)
		{
			return null;
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}
}
