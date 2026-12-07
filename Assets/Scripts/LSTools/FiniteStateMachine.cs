using System;
using System.Collections.Generic;

namespace LSTools
{
	public class FiniteStateMachine
	{
		public AEvent OnStateChanged;

		public AEvent OnHierarchyChanged;

		private Dictionary<int, AState> m_States;

		public int CurrentStateId { get; private set; }

		public FiniteStateMachine()
		{
			OnStateChanged = new AEvent();
			OnHierarchyChanged = new AEvent();
			m_States = new Dictionary<int, AState>();
			CurrentStateId = -1;
		}

		public void Update()
		{
			GetState(CurrentStateId)?.Update();
		}

		public void AddState(AState state)
		{
			if (state != null)
			{
				state.ParentFSM = this;
				m_States[state.Id] = state;
				if (state.FSM != null)
				{
					state.FSM.OnHierarchyChanged.AddListener(HandleHierarchyChanged);
				}
			}
		}

		public void TransitionTo(AState state)
		{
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
			TransitionTo(-1);
		}

		public AState GetCurrentState()
		{
			return GetState(CurrentStateId);
		}

		public AState GetState(int stateId)
		{
			if (m_States.ContainsKey(stateId))
			{
				return m_States[stateId];
			}
			return null;
		}

		public Dictionary<int, AState> GetStates()
		{
			return m_States;
		}

		public bool HasStates()
		{
			return m_States.Count > 0;
		}

		public bool IsActive()
		{
			return CurrentStateId != -1;
		}

		private void HandleHierarchyChanged()
		{
			OnHierarchyChanged.Invoke();
		}
	}
}
