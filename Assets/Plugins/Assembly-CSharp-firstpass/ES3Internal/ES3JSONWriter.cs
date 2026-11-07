using System.IO;
using System;using System.Globalization;using System.Text;
namespace ES3Internal
{
	internal class ES3JSONWriter : ES3Writer
	{
		internal StreamWriter baseWriter;

		private bool isFirstProperty;

		public ES3JSONWriter(Stream stream, ES3Settings settings)
			: this(stream, settings, writeHeaderAndFooter: true, mergeKeys: true)
		{
		}

		internal ES3JSONWriter(Stream stream, ES3Settings settings, bool writeHeaderAndFooter, bool mergeKeys)
			: base(null, writeHeaderAndFooter: false, overwriteKeys: false)
		{
		}

		internal override void WritePrimitive(int value)
		{
		}

		internal override void WritePrimitive(float value)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			float num = default;
			string value2 = num.ToString(invariantCulture);
			baseWriter.Write(value2);
		}

		internal override void WritePrimitive(bool value)
		{
		}

		internal override void WritePrimitive(decimal value)
		{
		}

		internal override void WritePrimitive(double value)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			double num = default;
			string value2 = num.ToString(invariantCulture);
			baseWriter.Write(value2);
		}

		internal override void WritePrimitive(long value)
		{
		}

		internal override void WritePrimitive(ulong value)
		{
		}

		internal override void WritePrimitive(uint value)
		{
		}

		internal override void WritePrimitive(byte value)
		{
		}

		internal override void WritePrimitive(sbyte value)
		{
		}

		internal override void WritePrimitive(short value)
		{
		}

		internal override void WritePrimitive(ushort value)
		{
		}

		internal override void WritePrimitive(char value)
		{
			char c = default;
			string value2 = c.ToString();
			WritePrimitive(value2);
		}

		internal override void WritePrimitive(byte[] value)
		{
		}

		internal override void WritePrimitive(string value)
		{
		}

		internal override void WriteNull()
		{
		}

		private static bool CharacterRequiresEscaping(char c)
		{
			return false;
		}

		private void WriteCommaIfRequired()
		{
		}

		internal override void WriteRawProperty(string name, byte[] value)
		{
		}

		internal override void StartWriteFile()
		{
		}

		internal override void EndWriteFile()
		{
		}

		internal override void StartWriteProperty(string name)
		{
		}

		internal override void EndWriteProperty(string name)
		{
		}

		internal override void StartWriteObject(string name)
		{
		}

		internal override void EndWriteObject(string name)
		{
		}

		internal override void StartWriteCollection(int length)
		{
		}

		internal override void EndWriteCollection()
		{
		}

		internal override void StartWriteCollectionItem(int index)
		{
		}

		internal override void EndWriteCollectionItem(int index)
		{
		}

		internal override void StartWriteDictionary(int length)
		{
		}

		internal override void EndWriteDictionary()
		{
		}

		internal override void StartWriteDictionaryKey(int index)
		{
		}

		internal override void EndWriteDictionaryKey(int index)
		{
		}

		internal override void StartWriteDictionaryValue(int index)
		{
		}

		internal override void EndWriteDictionaryValue(int index)
		{
		}

		public override void Dispose()
		{
			baseWriter.Dispose();
		}
	}
}
