using System;
using System.IO;
using System.Globalization;using System.Text;
namespace ES3Internal
{
	public class ES3JSONReader : ES3Reader
	{
		private const char endOfStreamChar = '\uffff';

		public StreamReader baseReader;

		internal ES3JSONReader(Stream stream, ES3Settings settings, bool readHeaderAndFooter = true)
			: base(null, readHeaderAndFooter: false)
		{
		}

		public override string ReadPropertyName()
		{
			return null;
		}

		protected override Type ReadKeyPrefix(bool ignoreType = false)
		{
			return null;
		}

		protected override void ReadKeySuffix()
		{
		}

		internal override bool StartReadObject()
		{
			return ReadNullOrCharIgnoreWhitespace('{');
		}

		internal override void EndReadObject()
		{
			char c = ReadCharIgnoreWhitespace('}');
		}

		internal override bool StartReadDictionary()
		{
			return false;
		}

		internal override void EndReadDictionary()
		{
		}

		internal override bool StartReadDictionaryKey()
		{
			//IL_0055: Expected Obj, but got I4
			char c = PeekCharIgnoreWhitespace();
			int num = c & 0xFFFF;
			if (num == 125)
			{
				char c2 = ReadCharIgnoreWhitespace();
			}
			object obj = num - 125;
			bool flag = obj == null;
			return !flag;
		}

		internal override void EndReadDictionaryKey()
		{
			char c = ReadCharIgnoreWhitespace(':');
		}

		internal override void StartReadDictionaryValue()
		{
		}

		internal override bool EndReadDictionaryValue()
		{
			return false;
		}

		internal override bool StartReadCollection()
		{
			return ReadNullOrCharIgnoreWhitespace('[');
		}

		internal override void EndReadCollection()
		{
		}

		internal override bool StartReadCollectionItem()
		{
			//IL_0055: Expected Obj, but got I4
			char c = PeekCharIgnoreWhitespace();
			int num = c & 0xFFFF;
			if (num == 93)
			{
				char c2 = ReadCharIgnoreWhitespace();
			}
			object obj = num - 93;
			bool flag = obj == null;
			return !flag;
		}

		internal override bool EndReadCollectionItem()
		{
			return false;
		}

		internal override bool Goto(string key)
		{
			return false;
		}

		protected void Reset()
		{
			//IL_0060: Expected I8, but got I4
			Stream baseStream = baseReader.BaseStream;
			long position = baseStream.Position;
			if (position != 0)
			{
				Stream baseStream2 = baseReader.BaseStream;
				baseStream2.Position = 0L;
				baseReader.DiscardBufferedData();
				SkipOpeningBraceOfFile();
			}
		}

		private void ReadString(StreamWriter writer, bool skip = false)
		{
		}

		internal override byte[] ReadElement(bool skip = false)
		{
			return null;
		}

		private char ReadOrSkipChar(StreamWriter writer, bool skip)
		{
			return '\0';
		}

		private char ReadCharIgnoreWhitespace()
		{
			return '\0';
		}

		private bool ReadNullOrCharIgnoreWhitespace(char expectedChar)
		{
			return false;
		}

		private char ReadCharIgnoreWhitespace(char expectedChar)
		{
			return '\0';
		}

		private bool ReadQuotationMarkOrNullIgnoreWhitespace()
		{
			return false;
		}

		private char PeekCharIgnoreWhitespace(char expectedChar)
		{
			return '\0';
		}

		private char PeekCharIgnoreWhitespace()
		{
			return '\0';
		}

		private void SkipWhiteSpace()
		{
		}

		private void SkipOpeningBraceOfFile()
		{
		}

		private static bool IsWhiteSpace(char c)
		{
			return false;
		}

		private static bool IsOpeningBrace(char c)
		{
			//IL_001c: Expected Obj, but got I4
			int num = c & 0xFFDF;
			object obj = num - 91;
			return obj == null;
		}

		private static bool IsEndOfValue(char c)
		{
			return false;
		}

		private static bool IsTerminator(char c)
		{
			//IL_001c: Expected Obj, but got I4
			int num = c & 0xFFDF;
			object obj = num - 93;
			return obj == null;
		}

		private static bool IsQuotationMark(char c)
		{
			return false;
		}

		private static bool IsEndOfStream(char c)
		{
			int num = ~(int)c;
			int num2 = 0xFFFF & num;
			return num2 == 0;
		}

		private string GetValueString()
		{
			return null;
		}

		internal override string Read_string()
		{
			return null;
		}

		internal override char Read_char()
		{
			string s = Read_string();
			return char.Parse(s);
		}

		internal override float Read_float()
		{
			string valueString = GetValueString();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return float.Parse(valueString, invariantCulture);
		}

		internal override int Read_int()
		{
			string valueString = GetValueString();
			return int.Parse(valueString);
		}

		internal override bool Read_bool()
		{
			string valueString = GetValueString();
			return bool.Parse(valueString);
		}

		internal override decimal Read_decimal()
		{
			string valueString = GetValueString();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return decimal.Parse(valueString, invariantCulture);
		}

		internal override double Read_double()
		{
			string valueString = GetValueString();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return double.Parse(valueString, invariantCulture);
		}

		internal override long Read_long()
		{
			string valueString = GetValueString();
			return long.Parse(valueString);
		}

		internal override ulong Read_ulong()
		{
			string valueString = GetValueString();
			return ulong.Parse(valueString);
		}

		internal override uint Read_uint()
		{
			string valueString = GetValueString();
			return uint.Parse(valueString);
		}

		internal override byte Read_byte()
		{
			string valueString = GetValueString();
			return (byte)int.Parse(valueString);
		}

		internal override sbyte Read_sbyte()
		{
			string valueString = GetValueString();
			return (sbyte)int.Parse(valueString);
		}

		internal override short Read_short()
		{
			string valueString = GetValueString();
			return (short)int.Parse(valueString);
		}

		internal override ushort Read_ushort()
		{
			string valueString = GetValueString();
			return (ushort)int.Parse(valueString);
		}

		internal override byte[] Read_byteArray()
		{
			string s = Read_string();
			return Convert.FromBase64String(s);
		}

		public override void Dispose()
		{
			baseReader.Dispose();
		}
	}
}
