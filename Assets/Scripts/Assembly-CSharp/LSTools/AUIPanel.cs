namespace LSTools
{
	public abstract class AUIPanel : AUIBehaviour
	{
		public override void Uninitialize()
		{
			m_Binder.Unbind();
			Hide();
		}
	}
}
