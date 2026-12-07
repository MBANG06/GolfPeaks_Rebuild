using System;
using System.IO;

namespace ES3Internal
{
	public class ES3FileStream : FileStream
	{
		private bool isDisposed;

		public ES3FileStream(string path, ES3FileMode fileMode, int bufferSize, bool useAsync)
			: base(GetPath(path, fileMode), GetFileMode(fileMode), GetFileAccess(fileMode), FileShare.None, bufferSize, useAsync)
		{
		}

		protected static string GetPath(string path, ES3FileMode fileMode)
		{
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (fileMode == ES3FileMode.Write)
			{
				string tempSuffix = string.IsNullOrEmpty(ES3.temporaryFileSuffix) ? ".tmp" : ES3.temporaryFileSuffix;
				return path + tempSuffix;
			}
			return path;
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
			return (fileMode == ES3FileMode.Read) ? FileAccess.Read : FileAccess.Write;
		}

		protected override void Dispose(bool disposing)
		{
			if (!isDisposed)
			{
				isDisposed = true;
				base.Dispose(disposing);
			}
		}
	}
}
