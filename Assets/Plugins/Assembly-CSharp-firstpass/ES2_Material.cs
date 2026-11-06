using System.ComponentModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_Material : ES2Type
{
	public ES2_Material()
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
