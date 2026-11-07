using System;using System.IO;using System.Runtime.CompilerServices;using System.Security.Cryptography;namespace MoodkieSecurity
{
	public class AESEncryptor
	{
		private string fPassword;

		private AESBits fEncryptionBits;

		private byte[] fSalt;

		public string Password
{			get
			{
				return fPassword;
			}
			set
			{
				fPassword = value;
			}
}
		public AESBits EncryptionBits
{			get
			{
				return fEncryptionBits;
			}
			set
			{
				fEncryptionBits = value;
			}
}
		public byte[] Salt
{			get
			{
				return fSalt;
			}
			set
			{
				fSalt = value;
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
