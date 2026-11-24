using LSTools;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIYesNoPanel : AUIPanel
{
	public readonly AEvent OnYesRequested = new AEvent();

	public readonly AEvent OnNoRequested = new AEvent();

	[SerializeField]
	private UIGolfButton m_YesButton;

	[SerializeField]
	private UIGolfButton m_NoButton;

	protected override bool m_InitializeVisible
	{
		get
		{
			return false;
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		m_Binder.Bind(m_YesButton.OnClicked, HandleYesClicked);
		m_Binder.Bind(m_NoButton.OnClicked, HandleNoClicked);
	}

	protected override void HandleShow()
	{
		base.HandleShow();
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			EventSystem current2 = EventSystem.current;
			current2.SetSelectedGameObject(null);
		}
	}

	private void HandleYesClicked()
	{
		OnYesRequested.Invoke();
	}

	private void HandleNoClicked()
	{
		OnNoRequested.Invoke();
	}
}
