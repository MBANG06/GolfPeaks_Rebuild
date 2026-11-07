using System.ComponentModel;
using System;
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_ES2AutoSaveManager : ES2Type
{
	public ES2_ES2AutoSaveManager()
		: base(null)
	{
	}

	public override void Write(object data, ES2Writer writer)
	{
	}

	public override object Read(ES2Reader reader)
	{
		if (reader != null)
		{
			reader.Skip();
			return null;
		}
		return new NullReferenceException();
	}

	public override void Read(ES2Reader reader, object obj)
	{
	}
}
