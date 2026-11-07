using System.ComponentModel;
using System;using System.IO;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_short : ES2Type
{
	public ES2_short()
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
