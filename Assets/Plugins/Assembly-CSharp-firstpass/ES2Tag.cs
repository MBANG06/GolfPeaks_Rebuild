public struct ES2Tag
{
	public string tag;

	public long position;

	public long settingsPosition;

	public long nextTagPosition;

	public bool isNull;

	public ES2Tag(string tag, long position, long settingsPosition, long nextTagPosition)
	{
		this.tag = null;
		this.position = 0L;
		this.settingsPosition = 0L;
		this.nextTagPosition = 0L;
		isNull = false;
	}

	public ES2Tag(bool isNull)
	{
		tag = null;
		position = 0L;
		settingsPosition = 0L;
		nextTagPosition = 0L;
		this.isNull = false;
	}
}
