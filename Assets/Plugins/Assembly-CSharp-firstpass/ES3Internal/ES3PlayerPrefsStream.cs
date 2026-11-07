using System.IO;
using System;using UnityEngine;
namespace ES3Internal
{
	internal class ES3PlayerPrefsStream : MemoryStream
	{
		private string path;

		private bool append;

		private bool isWriteStream;

		private bool isDisposed;

		public ES3PlayerPrefsStream(string path)
			: base(GetData(path, isWriteStream: false))
		{
			this.path = path;
			append = false;
		}

		public ES3PlayerPrefsStream(string path, int bufferSize, bool append = false)
			: base(bufferSize)
		{
			this.path = path;
			this.append = append;
			isWriteStream = true;
		}

		private static byte[] GetData(string path, bool isWriteStream)
		{
			return null;
		}

		protected override void Dispose(bool disposing)
		{
		}
	}
}
