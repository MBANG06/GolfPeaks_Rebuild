using System.ComponentModel;
using System;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_Color : ES2Type
{
	public ES2_Color()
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
