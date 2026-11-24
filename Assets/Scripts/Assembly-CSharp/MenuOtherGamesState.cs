using LSTools;
using Rewired;
using UnityEngine;

public class MenuOtherGamesState : AGameState
{
	public readonly AEvent OnCloseRequested;

	private UIOtherGamesPanel m_Panel;

	public MenuOtherGamesState()
		: base(EGameStateID.MenuOtherGames)
	{
		OnCloseRequested = new AEvent();
	}

	protected override void HandleEnter(AState prevState)
	{
		m_Panel = GolfManager.Instance.Menu.UI.CurrentPanel.OtherGamesPanel;
		if (m_Panel != null)
		{
			m_Binder.Bind(m_Panel.OnCloseRequested, HandleCloseRequested);
			m_Panel.Show();
		}
		else
		{
			OnCloseRequested.Invoke();
		}
	}

	protected override void HandleUpdate()
	{
		UpdateInput();
	}

	protected override void HandleLeave(AState nextState)
	{
		m_Panel.Hide();
		m_Binder.Unbind();
	}

	private void UpdateInput()
	{
		Player rewiredPlayer = (InputManager.GetLastActiveControllerType() != ControllerType.Custom) ? InputManager.GetRewiredPlayer() : null;
		if (Input.GetKeyDown(KeyCode.Escape) || (rewiredPlayer != null && rewiredPlayer.GetButtonDown("act_B")))
		{
			HandleCloseRequested();
		}
	}

	private void HandleCloseRequested()
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		OnCloseRequested.Invoke();
	}
}
