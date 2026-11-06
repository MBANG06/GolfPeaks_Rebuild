using System;
using UnityEngine;

namespace LSTools
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
	public class ReadOnlyAttribute : PropertyAttribute
	{
	}
}
