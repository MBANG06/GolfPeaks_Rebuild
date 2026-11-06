using System.Collections.Generic;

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
				Event = null;
				Action = null;
			}
		}

		protected readonly HashSet<ABinding> m_Bindings;

		protected void HandleBind(ABinding binding)
		{
		}

		protected void HandleUnbind(ABinding binding)
		{
		}

		public void Unbind()
		{
		}
	}
}
