using System;
using System.IO;

namespace ES3Internal
{
	public class ES3FileStream : FileStream
	{
		private bool isDisposed;

		public ES3FileStream(string path, ES3FileMode fileMode, int bufferSize, bool useAsync)
			: base((IntPtr)0, (FileAccess)0)
		{
		}

		protected static string GetPath(string path, ES3FileMode fileMode)
		{
			return null;
		}

		protected static FileMode GetFileMode(ES3FileMode fileMode)
		{
			FileMode result = ((fileMode != ES3FileMode.Write) ? FileMode.Append : FileMode.Create);
			if (fileMode == ES3FileMode.Read)
			{
				return FileMode.Open;
			}
			return result;
		}

		protected static FileAccess GetFileAccess(ES3FileMode fileMode)
		{
			return (FileAccess)0;
		}

		protected override void Dispose(bool disposing)
		{
			if (~(isDisposed ? 1u : 0u) != 0)
			{
				isDisposed = true;
				base.Dispose(disposing);
			}
		}
	}
}
