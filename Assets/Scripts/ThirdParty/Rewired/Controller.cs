namespace Rewired
{
	public class Controller
	{
		public ControllerType type { get; internal set; }

		public int id { get; internal set; }

		public string name { get; internal set; }

		public bool enabled { get; internal set; }

		public Controller(ControllerType type, int id)
		{
			this.type = type;
			this.id = id;
			name = type.ToString();
			enabled = true;
		}

		public Controller()
		{
		}
	}
}
