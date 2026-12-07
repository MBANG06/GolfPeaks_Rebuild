using System.IO;
using System;using System.Security.Cryptography;
namespace ES3Internal
{
	public class AESEncryptionAlgorithm : EncryptionAlgorithm
	{
		private const int ivSize = 16;

		private const int keySize = 16;

		private const int pwIterations = 100;

		public override void Encrypt(Stream input, Stream output, string password, int bufferSize)
		{
		}

		public override void Decrypt(Stream input, Stream output, string password, int bufferSize)
		{
		}
	}
}
