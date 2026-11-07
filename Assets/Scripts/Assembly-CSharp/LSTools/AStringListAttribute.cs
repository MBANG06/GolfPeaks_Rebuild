using UnityEngine;

namespace LSTools
{
	public abstract class AStringListAttribute : PropertyAttribute
	{
		public string[] List { get; private set; }

		public AStringListAttribute(params string[] list)
		{
			List = list;
		}
	}
}
