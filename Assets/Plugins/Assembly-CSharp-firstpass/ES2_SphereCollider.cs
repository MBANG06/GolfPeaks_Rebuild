using System.ComponentModel;
using System;using System.IO;using UnityEngine;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_SphereCollider : ES2Type
{
	public ES2_SphereCollider()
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

	public override void Read(ES2Reader reader, object c)
	{
	}
}
