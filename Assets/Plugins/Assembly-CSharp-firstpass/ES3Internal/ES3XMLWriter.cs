using System.Collections.Generic;
using System.IO;
using System;using System.Text;
namespace ES3Internal
{
	internal class ES3XMLWriter : ES3Writer
	{
		internal StreamWriter baseWriter;

		public ES3XMLWriter(Stream stream, ES3Settings settings)
			: this(stream, settings, writeHeaderAndFooter: true, overwriteKeys: true)
		{
		}

		internal ES3XMLWriter(Stream stream, ES3Settings settings, bool writeHeaderAndFooter, bool overwriteKeys)
			: base(null, writeHeaderAndFooter: false, overwriteKeys: false)
		{
		}

		internal override void WritePrimitive(int value)
		{
		}

		internal override void WritePrimitive(float value)
		{
		}

		internal override void WritePrimitive(bool value)
		{
		}

		internal override void WritePrimitive(char value)
		{
		}

		internal override void WritePrimitive(decimal value)
		{
		}

		internal override void WritePrimitive(double value)
		{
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

		internal override void WritePrimitive(string value)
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

		internal override void WritePrimitive(byte[] value)
		{
		}

		internal override void WriteRawProperty(string name, byte[] bytes)
		{
		}

		internal override void StartWriteFile()
		{
		}

		internal override void EndWriteFile()
		{
		}

		internal override void StartWriteObject(string name)
		{
			StartWriteProperty(name);
		}

		internal override void EndWriteObject(string name)
		{
		}

		internal override void StartWriteProperty(string name)
		{
		}

		protected void StartWriteProperty(string name, ICollection<KeyValuePair<string, object>> attributes = null)
		{
		}

		internal override void EndWriteProperty(string name)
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

		internal override void WriteNull()
		{
		}

		public override void Dispose()
		{
			baseWriter.Dispose();
		}
	}
}
