using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using ES3Types;
using UnityEngine;
using System.Collections;using ES3Internal;
public abstract class ES3Writer : IDisposable
{
	public ES3Settings settings;

	protected HashSet<string> keysToDelete;

	internal bool writeHeaderAndFooter;

	internal bool overwriteKeys;

	internal abstract void WriteNull();

	internal abstract void StartWriteFile();

	internal abstract void EndWriteFile();

	internal abstract void StartWriteObject(string name);

	internal abstract void EndWriteObject(string name);

	internal abstract void StartWriteProperty(string name);

	internal abstract void EndWriteProperty(string name);

	internal abstract void StartWriteCollection(int length);

	internal abstract void EndWriteCollection();

	internal abstract void StartWriteCollectionItem(int index);

	internal abstract void EndWriteCollectionItem(int index);

	internal abstract void StartWriteDictionary(int length);

	internal abstract void EndWriteDictionary();

	internal abstract void StartWriteDictionaryKey(int index);

	internal abstract void EndWriteDictionaryKey(int index);

	internal abstract void StartWriteDictionaryValue(int index);

	internal abstract void EndWriteDictionaryValue(int index);

	public abstract void Dispose();

	internal abstract void WriteRawProperty(string name, byte[] bytes);

	internal abstract void WritePrimitive(int value);

	internal abstract void WritePrimitive(float value);

	internal abstract void WritePrimitive(bool value);

	internal abstract void WritePrimitive(decimal value);

	internal abstract void WritePrimitive(double value);

	internal abstract void WritePrimitive(long value);

	internal abstract void WritePrimitive(ulong value);

	internal abstract void WritePrimitive(uint value);

	internal abstract void WritePrimitive(byte value);

	internal abstract void WritePrimitive(sbyte value);

	internal abstract void WritePrimitive(short value);

	internal abstract void WritePrimitive(ushort value);

	internal abstract void WritePrimitive(char value);

	internal abstract void WritePrimitive(string value);

	internal abstract void WritePrimitive(byte[] value);

	protected ES3Writer(ES3Settings settings, bool writeHeaderAndFooter, bool overwriteKeys)
	{
	}

	public virtual void Write<T>(string key, object value)
	{
		// ILSpy could not decompile this member: Error decompiling @0600043E ES3Writer.Write: Index was outside the bounds of the array.
		// Please report the exception below,
		// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
		// Error decompiling @0600043E ES3Writer.Write
		// in assembly "C:\Users\vclmi\Documents\ProjectGame\TestRV\GolfPeaks_analysis\cpp2il_ilrecovery3\Assembly-CSharp-firstpass.dll"
		//  ---> System.IndexOutOfRangeException: Index was outside the bounds of the array.
		//    at Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException() + 0x24
		//    at ICSharpCode.Decompiler.Util.BitSet.get_Item(Int32) + 0x2b
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadBlock(ILReader.ImportedBlock, CancellationToken) + 0x1e1
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadInstructions(CancellationToken) + 0xa7
		//    at ICSharpCode.Decompiler.IL.ILReader.ReadIL(MethodDefinitionHandle, MethodBodyBlock, GenericContext, ILFunctionKind, CancellationToken) + 0x54
		//    at ICSharpCode.Decompiler.CSharp.CSharpDecompiler.DecompileBody(IMethod, EntityDeclaration, DecompileRun, ITypeResolveContext, ExtensionInfo) + 0x252
		// -- continuing with outer exception (ICSharpCode.Decompiler.DecompilerException) --
		// 
	}

	internal virtual void Write(string key, Type type, byte[] value)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual void Write(Type type, string key, object value)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual void Write(object value, ES3.ReferenceMode memberReferenceMode = ES3.ReferenceMode.ByRef)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual void Write(object value, ES3Type type, ES3.ReferenceMode memberReferenceMode = ES3.ReferenceMode.ByRef)
	{
	}

	internal virtual void WriteRef(UnityEngine.Object obj)
	{
	}

	public virtual void WriteProperty(string name, object value)
	{
	}

	public virtual void WriteProperty(string name, object value, ES3.ReferenceMode memberReferenceMode)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual void WriteProperty(string name, object value, ES3Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual void WriteProperty(string name, object value, ES3Type type, ES3.ReferenceMode memberReferenceMode)
	{
	}

	public virtual void WriteProperty<T>(string name, object value)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WritePropertyByRef(string name, UnityEngine.Object value)
	{
	}

	public void WritePrivateProperty(string name, object objectContainingProperty)
	{
	}

	public void WritePrivateField(string name, object objectContainingField)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WritePrivateProperty(string name, object objectContainingProperty, ES3Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WritePrivateField(string name, object objectContainingField, ES3Type type)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WritePrivatePropertyByRef(string name, object objectContainingProperty)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WritePrivateFieldByRef(string name, object objectContainingField)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void WriteType(Type type)
	{
	}

	public static ES3Writer Create(string filePath, ES3Settings settings)
	{
		return null;
	}

	public static ES3Writer Create(ES3Settings settings)
	{
		return Create(settings, writeHeaderAndFooter: true, overwriteKeys: true, append: false);
	}

	internal static ES3Writer Create(ES3Settings settings, bool writeHeaderAndFooter, bool overwriteKeys, bool append)
	{
		return null;
	}

	internal static ES3Writer Create(Stream stream, ES3Settings settings, bool writeHeaderAndFooter, bool overwriteKeys)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual void MarkKeyForDeletion(string key)
	{
		bool flag = ((HashSet<object>)(object)keysToDelete).Add((object)key);
	}

	protected void Merge()
	{
	}

	protected void Merge(ES3Reader reader)
	{
	}

	public virtual void Save()
	{
	}

	public virtual void Save(bool overwriteKeys)
	{
		if (overwriteKeys)
		{
			Merge();
		}
		EndWriteFile();
		Dispose();
		ES3IO.CommitBackup(settings);
	}
}
