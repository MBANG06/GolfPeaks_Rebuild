using System.Collections.Generic;
using System;using System.Runtime.CompilerServices;
public class ES2CachedFile
{
	private Dictionary<string, ES2Tag> tagCache;

	public void AddTag(string tag, long position, long settingsPosition, long nextTagPosition)
	{
	}

	public void AddTag(ES2Tag tag)
	{
	}

	public ES2Tag AddOrUpdateTag(string tag, long position, long settingsPosition, long nextTagPosition)
	{
		return default;
	}

	public ES2Tag GetTag(string tag)
	{
		return default;
	}

	public bool RemoveTag(string tag)
	{
		return false;
	}

	public void RenameTag(string oldTag, string newTag)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
