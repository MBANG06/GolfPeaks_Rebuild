internal sealed class ES2MemoryStream : ES2Stream
{
	public byte[] storedBytes;

	public ES2MemoryStream(ES2Settings settings)
	{
	}

	public ES2MemoryStream(byte[] bytes, ES2Settings settings)
	{
	}

	public ES2MemoryStream()
	{
	}

	public override void Store()
	{
	}

	public override bool MayRequireOverwrite()
	{
		return false;
	}

	public override byte[] ReadAllBytes()
	{
		return null;
	}
}
