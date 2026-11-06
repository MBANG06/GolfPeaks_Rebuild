using System.Collections.Generic;

namespace LSTools
{
	public class FiniteStateMachine
	{
		public AEvent OnStateChanged;

		public AEvent OnHierarchyChanged;

		private Dictionary<int, AState> m_States;

		public int CurrentStateId { get; private set; }

		public void Update()
		{
		}

		public void AddState(AState state)
		{
		}

		public void TransitionTo(AState state)
		{
		}

		public void TransitionTo(int nextStateId)
		{
		}

		public void Reset()
		{
		}

		public AState GetCurrentState()
		{
			return null;
		}

		public AState GetState(int stateId)
		{
			return null;
		}

		public Dictionary<int, AState> GetStates()
		{
			return null;
		}

		public bool HasStates()
		{
			return false;
		}

		public bool IsActive()
		{
			return false;
		}

		private void HandleHierarchyChanged()
		{
		}
	}
}
