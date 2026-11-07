using System.ComponentModel;
using System.IO;
using System;using UnityEngine;
public abstract class ES2Stream
{
	public enum Operation
	{
		Read = 0,
		Write = 1
	}

	public ES2Settings settings;

	public Stream stream;

	public long Length
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public abstract void Store();

	public abstract bool MayRequireOverwrite();

	public byte[] ReadBytes(int count)
	{
		return null;
	}

	public virtual byte[] ReadAllBytes()
	{
		return null;
	}

	protected void WriteToStreamFast(Stream writableStream)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected void WriteToStreamLowMemory(Stream writableStream)
	{
	}

	public static ES2Stream Create(byte[] bytes, ES2Settings settings)
	{
		return null;
	}

	public static ES2Stream Create(ES2Settings settings, Operation operation)
	{
		return null;
	}
}
