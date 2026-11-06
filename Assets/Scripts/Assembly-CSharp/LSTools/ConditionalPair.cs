namespace LSTools
{
	public struct ConditionalPair
	{
		public string VariableA;

		public bool ATrue;

		public string VariableB;

		public bool BTrue;

		public ELogicOperator Operator;

		public ConditionalPair(string varA, string varB)
		{
			VariableA = null;
			ATrue = false;
			VariableB = null;
			BTrue = false;
			Operator = ELogicOperator.AND;
		}

		public ConditionalPair(string varA, string varB, ELogicOperator op)
		{
			VariableA = null;
			ATrue = false;
			VariableB = null;
			BTrue = false;
			Operator = ELogicOperator.AND;
		}

		public ConditionalPair(string varA, bool a, string varB, bool b)
		{
			VariableA = null;
			ATrue = false;
			VariableB = null;
			BTrue = false;
			Operator = ELogicOperator.AND;
		}

		public ConditionalPair(string varA, bool a, string varB, bool b, ELogicOperator op)
		{
			VariableA = null;
			ATrue = false;
			VariableB = null;
			BTrue = false;
			Operator = ELogicOperator.AND;
		}
	}
}
