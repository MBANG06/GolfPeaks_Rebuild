using System.ComponentModel;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ES2_Quaternion : ES2Type
{
	public ES2_Quaternion()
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
