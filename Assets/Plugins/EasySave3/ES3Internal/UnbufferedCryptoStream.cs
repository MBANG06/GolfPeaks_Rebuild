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
			this.stream = stream;
			this.isReadStream = isReadStream;
			this.password = password;
			this.bufferSize = bufferSize;
			this.alg = alg;
			if (isReadStream && alg != null && stream != null)
			{
				alg.Decrypt(stream, this, password, bufferSize);
				Position = 0L;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (!isReadStream && alg != null && stream != null)
			{
				alg.Encrypt(this, stream, password, bufferSize);
			}
			if (stream != null)
			{
				stream.Dispose();
			}
			base.Dispose(disposing);
		}
	}
}
