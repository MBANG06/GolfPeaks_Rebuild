using System.Collections.Generic;
using LSTools;
using UnityEngine;

public class UIWorldButtonsPanel : AUIBehaviour
{
	public readonly AEvent<WorldData> OnWorldRequested;

	public readonly AEvent OnPrevWorldRequested;

	public readonly AEvent OnNextWorldRequested;

	[SerializeField]
	private UIWorldButton m_ButtonTemplate;

	[SerializeField]
	private RectTransform m_ButtonDir;

	[Space]
	[SerializeField]
	private UIButton m_LeftArrowButton;

	[SerializeField]
	private UIButton m_RightArrowButton;

	private List<UIWorldButton> m_InstantiatedButtons;

	private new readonly AEventBinder m_Binder;

	public WorldData CurrentWorld { get; private set; }

	public UIWorldButtonsPanel()
	{
		OnWorldRequested = new AEvent<WorldData>();
		OnPrevWorldRequested = new AEvent();
		OnNextWorldRequested = new AEvent();
		m_InstantiatedButtons = new List<UIWorldButton>();
		m_Binder = new AEventBinder();
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public override void Initialize()
	{
		base.Initialize();
		m_ButtonTemplate.gameObject.SetActive(value: false);
		if (m_LeftArrowButton != null)
		{
			m_Binder.Bind(m_LeftArrowButton.OnEnter, HandleWorldButtonSelected);
			m_Binder.Bind(m_LeftArrowButton.OnSelected, HandleWorldButtonSelected);
			m_Binder.Bind(m_LeftArrowButton.OnClicked, HandleLeftArrowClicked);
		}
		if (m_RightArrowButton != null)
		{
			m_Binder.Bind(m_RightArrowButton.OnEnter, HandleWorldButtonSelected);
			m_Binder.Bind(m_RightArrowButton.OnSelected, HandleWorldButtonSelected);
			m_Binder.Bind(m_RightArrowButton.OnClicked, HandleRightArrowClicked);
		}
	}

	public void LoadWorlds(LevelSelectData data)
	{
		ClearList();
		if (!(data != null))
		{
			return;
		}
		for (int i = 0; i < data.Worlds.Count; i++)
		{
			UIWorldButton uIWorldButton = UnityEngine.Object.Instantiate(m_ButtonTemplate, m_ButtonDir);
			uIWorldButton.SetWorld(data.Worlds[i]);
			m_Binder.Bind(uIWorldButton.OnEnter, HandleWorldButtonSelected);
			m_Binder.Bind(uIWorldButton.OnSelected, HandleWorldButtonSelected);
			m_Binder.Bind(uIWorldButton.OnWorldRequested, HandleWorldRequested);
			uIWorldButton.gameObject.SetActive(value: true);
			uIWorldButton.SetSelected(set: false);
			m_InstantiatedButtons.Add(uIWorldButton);
		}
	}

	public void RequestWorld(WorldData data, bool callback = true)
	{
		if (CurrentWorld == data)
		{
			return;
		}
		CurrentWorld = data;
		for (int i = 0; i < m_InstantiatedButtons.Count; i++)
		{
			UIWorldButton uIWorldButton = m_InstantiatedButtons[i];
			if (uIWorldButton != null)
			{
				uIWorldButton.SetSelected(uIWorldButton.Data == CurrentWorld);
			}
		}
		if (callback)
		{
			OnWorldRequested.Invoke(CurrentWorld);
		}
	}

	private void ClearList()
	{
		for (int i = 0; i < m_InstantiatedButtons.Count; i++)
		{
			UnityEngine.Object.Destroy(m_InstantiatedButtons[i].gameObject);
		}
		m_InstantiatedButtons.Clear();
	}

	private void HandleWorldButtonSelected(UIButton button)
	{
		int touchCount = InputManager.GetTouchCount();
		if (touchCount == 0)
		{
			GolfManager.PlaySFX(ESFXType.ButtonSelect);
		}
	}

	private void HandleWorldRequested(WorldData data)
	{
		GolfManager.PlaySFX(ESFXType.ButtonClick);
		RequestWorld(data);
	}

	private void HandleLeftArrowClicked()
	{
		OnPrevWorldRequested.Invoke();
	}

	private void HandleRightArrowClicked()
	{
		OnNextWorldRequested.Invoke();
	}
}
