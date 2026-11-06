using System.IO;

internal sealed class ES2PlayerPrefsStream : ES2Stream
{
	public ES2PlayerPrefsStream(ES2Settings settings, Operation operation)
	{
	}

	public override void Store()
	{
	}

	private void StoreRaw()
	{
	}

	private void StoreRaw(byte[] bytes)
	{
	}

	private void StoreRaw(string bytes)
	{
	}

	private void AppendRaw(byte[] bytes)
	{
	}

	private Stream CreateStorageStream()
	{
		return null;
	}

	private Stream CreateReadStream()
	{
		return null;
	}

	private Stream CreateWriteStream()
	{
		return null;
	}

	public override bool MayRequireOverwrite()
	{
		return false;
	}
}
