using System.ComponentModel;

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
		return null;
	}

	public override void Read(ES2Reader reader, object obj)
	{
	}
}
