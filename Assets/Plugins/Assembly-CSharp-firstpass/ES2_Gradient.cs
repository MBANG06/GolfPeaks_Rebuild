using System.ComponentModel;
using System;using UnityEngine;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_Gradient : ES2Type
{
	public ES2_Gradient()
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
}
