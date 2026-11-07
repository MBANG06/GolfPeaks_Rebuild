using System.IO;using UnityEngine;internal sealed class ES2ResourcesStream : ES2Stream
{
	public ES2ResourcesStream(ES2Settings settings)
	{
	}

	public override void Store()
	{
	}

	public override bool MayRequireOverwrite()
	{
		return false;
	}
}
