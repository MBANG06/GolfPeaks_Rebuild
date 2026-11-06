using System.IO;

internal sealed class ES2FileStream : ES2Stream
{
	public ES2FileStream(ES2Settings settings, Operation operation)
	{
	}

	public override void Store()
	{
	}

	private Stream CreateStorageStream()
	{
		return null;
	}

	private Stream CreateWriteStream()
	{
		return null;
	}

	private Stream CreateReadStream()
	{
		return null;
	}

	public override bool MayRequireOverwrite()
	{
		return false;
	}
}
