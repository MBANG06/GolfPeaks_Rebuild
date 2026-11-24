using LSTools;
using UnityEngine;

public class MenuGameTransitionState : AGameState
{
	private static readonly Color FALLBACK_COLOR = new Color32(219, 250, 237, 255);

	public readonly AEvent OnFinished;

	private UITransitionPanel m_Panel;

	private bool m_IsShowing;

	public MenuGameTransitionState()
		: base(EGameStateID.MenuGameTransition)
	{
		OnFinished = new AEvent();
		m_IsShowing = true;
	}

	protected override void HandleEnter(AState prevState)
	{
		MenuManager menuManager = GolfManager.Instance.Menu;
		LevelData targetLevel = menuManager.Flow.TargetLevel;
		UILevelSelectPanel levelSelectPanel = menuManager.UI.LevelSelectPanel;
		Vector3 origin = Vector3.zero;
		UILevelButton levelButton = levelSelectPanel.GetLevelButton(targetLevel);
		if (levelButton != null && m_IsShowing)
		{
			origin = levelButton.Transform.position;
		}
		Color col = FALLBACK_COLOR;
		if (targetLevel != null)
		{
			WorldPaletteData palette = targetLevel.GetPalette();
			if (palette != null)
			{
				col = palette.BackgroundColor;
			}
		}
		if (m_IsShowing)
		{
			AudioManager audio = GolfManager.Instance.Audio;
			if (audio != null)
			{
				audio.FadeOutMusic();
			}
		}
		m_Panel = menuManager.UI.TransitionPanel;
		m_Binder.Bind(m_Panel.OnFinished, HandleTransitionFinished);
		m_Panel.Show();
		m_Panel.StartTransition(origin, col, m_IsShowing);
	}

	public void SetShow(bool set)
	{
		m_IsShowing = set;
	}

	public void SetPanelColor(Color col)
	{
		m_Panel.SetColor(col);
	}

	private void HandleTransitionFinished()
	{
		OnFinished.Invoke();
	}
}
