using LSTools;
using Rewired;

public class MenuLevelSelectState : AGameState
{
	public readonly AEvent<LevelData> OnLevelRequested;

	public readonly AEvent OnOptionsRequested;

	public readonly AEvent OnQuitRequested;

	private UILevelSelectPanel m_Panel;

	private bool m_ShouldHidePanel;

	private const float SCROLL_SENSITIVITY = 0.5f;

	public MenuLevelSelectState()
		: base(EGameStateID.MenuLevelSelect)
	{
	}

	protected override void HandleEnter(AState prevState)
	{
	}

	protected override void HandleUpdate()
	{
	}

	protected override void HandleLeave(AState nextState)
	{
	}

	private void UpdateInput()
	{
	}

	private void UpdateWorldInput(Player player)
	{
	}

	private void UpdateOptionsInput(Player player)
	{
	}

	private void UpdateQuitInput()
	{
	}

	public void SetShouldHidePanel(bool set)
	{
	}

	private void UpdateCarouselScrollWheel()
	{
	}

	private void HandleLevelRequested(LevelData data)
	{
	}

	private void HandleInputSourceChanged(Controller controller)
	{
	}
}
