using System;
using UnityEngine;

namespace LSTools
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
	public class ConditionalAttribute : PropertyAttribute
	{
		public string VariableName;

		public bool IsTrue;

		public bool HideInInspector;

		public ConditionalPair Pair;

		public ConditionalAttribute(string variableName)
		{
		}

		public ConditionalAttribute(string variableName, bool isTrue, bool hideInInspector)
		{
		}

		public ConditionalAttribute(string variableNameA, string variableNameB)
		{
		}

		public ConditionalAttribute(string variableNameA, string variableNameB, ELogicOperator op)
		{
		}
	}
}
