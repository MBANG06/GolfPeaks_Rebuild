namespace MoodkieSecurity
{
	public class AESEncryptor
	{
		private string fPassword;

		private AESBits fEncryptionBits;

		private byte[] fSalt;

		public string Password
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AESBits EncryptionBits
		{
			get
			{
				return AESBits.BITS128;
			}
			set
			{
			}
		}

		public byte[] Salt
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public AESEncryptor(string password, AESBits encryptionBits)
		{
		}

		public AESEncryptor(string password, AESBits encryptionBits, byte[] salt)
		{
		}

		private byte[] Encrypt(byte[] data, byte[] key, byte[] iV)
		{
			return null;
		}

		public byte[] Encrypt(byte[] data)
		{
			return null;
		}

		private byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
		{
			return null;
		}

		public byte[] Decrypt(byte[] data)
		{
			return null;
		}
	}
}
