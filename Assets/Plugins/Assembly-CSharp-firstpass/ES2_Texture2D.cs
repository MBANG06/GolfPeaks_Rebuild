using System.ComponentModel;
using System;using System.IO;using UnityEngine;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_Texture2D : ES2Type
{
	public ES2_Texture2D()
		: base(null)
	{
	}

	public override void Write(object data, ES2Writer writer)
	{
	}

	public override object Read(ES2Reader reader)
	{
		return null;
	}

	public override void Read(ES2Reader reader, object obj)
	{
	}
}
