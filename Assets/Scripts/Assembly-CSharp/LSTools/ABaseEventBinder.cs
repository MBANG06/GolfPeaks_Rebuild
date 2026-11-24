using System.Collections.Generic;
using System;
namespace LSTools
{
	public abstract class ABaseEventBinder
	{
		protected struct ABinding
		{
			public ABaseEvent Event;

			public object Action;

			public ABinding(ABaseEvent e, object action)
			{
				Event = e;
				Action = action;
			}
		}

		protected readonly HashSet<ABinding> m_Bindings;

		protected ABaseEventBinder()
		{
			m_Bindings = new HashSet<ABinding>();
		}

		protected void HandleBind(ABinding binding)
		{
			if (binding.Event != null && !m_Bindings.Contains(binding))
			{
				m_Bindings.Add(binding);
				binding.Event.AddListener(binding.Action);
			}
		}

		protected void HandleUnbind(ABinding binding)
		{
			if (m_Bindings.Remove(binding))
			{
				binding.Event.RemoveListener(binding.Action);
			}
		}

		public void Unbind()
		{
			foreach (ABinding binding in m_Bindings)
			{
				binding.Event.RemoveListener(binding.Action);
			}
			m_Bindings.Clear();
		}
	}
}
