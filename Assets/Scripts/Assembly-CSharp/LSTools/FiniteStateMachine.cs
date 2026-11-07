using System.Collections.Generic;
using System;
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
			GetState(CurrentStateId)?.Update();
		}

		public void AddState(AState state)
		{
		}

		public void TransitionTo(AState state)
		{
			//IL_003c: Expected I4, but got I8
			if (state != null)
			{
				TransitionTo(state.Id);
			}
			else
			{
				TransitionTo(-1);
			}
		}

		public void TransitionTo(int nextStateId)
		{
			//IL_009d: Expected I4, but got I8
			AState state = GetState(CurrentStateId);
			AState state2 = GetState(nextStateId);
			state?.Leave(state2);
			CurrentStateId = nextStateId;
			if (state2 != null)
			{
				state2.Enter(state);
			}
			else
			{
				CurrentStateId = -1;
			}
			OnStateChanged.Invoke();
			OnHierarchyChanged.Invoke();
		}

		public void Reset()
		{
			//IL_000f: Expected I4, but got I8
			TransitionTo(-1);
		}

		public AState GetCurrentState()
		{
			return GetState(CurrentStateId);
		}

		public AState GetState(int stateId)
		{
			if (m_States != null)
			{
				if (!((Dictionary<int, object>)(object)m_States).ContainsKey(stateId))
				{
					return null;
				}
				if (m_States != null)
				{
					return (AState)((Dictionary<int, object>)(object)m_States)[stateId];
				}
			}
			return (AState)(object)new NullReferenceException();
		}

		public Dictionary<int, AState> GetStates()
		{
			return m_States;
		}

		public bool HasStates()
		{
			return false;
		}

		public bool IsActive()
		{
			//IL_0010: Expected Obj, but got I4
			object obj = CurrentStateId + 1;
			bool flag = obj == null;
			return !flag;
		}

		private void HandleHierarchyChanged()
		{
			OnHierarchyChanged.Invoke();
		}
	}
}
