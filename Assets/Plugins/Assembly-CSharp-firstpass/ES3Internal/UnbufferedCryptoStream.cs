using System.IO;

namespace ES3Internal
{
	public class UnbufferedCryptoStream : MemoryStream
	{
		private readonly Stream stream;

		private readonly bool isReadStream;

		private string password;

		private int bufferSize;

		private EncryptionAlgorithm alg;

		public UnbufferedCryptoStream(Stream stream, bool isReadStream, string password, int bufferSize, EncryptionAlgorithm alg)
		{
		}

		protected override void Dispose(bool disposing)
		{
			//IL_0016: Expected Obj, but got I4
			bool flag = (byte)(~(isReadStream ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				alg.Encrypt(this, stream, password, bufferSize);
			}
			stream.Dispose();
			base.Dispose(disposing);
		}
	}
}
