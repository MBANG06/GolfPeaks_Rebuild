using System;using System.Collections.Generic;using System.Runtime.CompilerServices;using UnityEngine;public sealed class ES2_GameObject : ES2Type
{
	public ES2_GameObject()
		: base(null)
	{
	}

	public override void Write(object data, ES2Writer writer)
	{
	}

	public override void Read(ES2Reader reader, object c)
	{
	}

	public override object Read(ES2Reader reader)
	{
		return null;
	}
}
