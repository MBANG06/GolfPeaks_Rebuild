using System.ComponentModel;
using System;using System.IO;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_Vector3 : ES2Type
{
	public ES2_Vector3()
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
