using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UIWorldButton : UIGolfButton
{
	public readonly AEvent<WorldData> OnWorldRequested = new AEvent<WorldData>();

	[SerializeField]
	private Image m_Image;

	[SerializeField]
	private Image m_CrownImage;

	[SerializeField]
	private Sprite m_DefaultSprite;

	[SerializeField]
	private Sprite m_SelectedSprite;

	private new readonly AEventBinder m_Binder;

	private static Color UNLOCKED_COLOR = Color.white;

	private static Color LOCKED_COLOR = new Color(0.7f, 0.8f, 0.8f, 1f);

	public WorldData Data { get; private set; }

	public bool IsSelected { get; private set; }

	public bool IsUnlocked { get; private set; }

	public UIWorldButton()
	{
		m_Binder = new AEventBinder();
	}

	public void SetWorld(WorldData data)
	{
		Data = data;
		UpdateVisuals();
		if (!IsUnlocked)
		{
			m_Binder.Bind(GolfManager.Instance.OnDebugLevelUnlockEnabled, HandleLevelUnlockEnabled);
		}
		m_Binder.Bind(GolfManager.Instance.Save.OnSaveLoaded, HandleSaveLoaded);
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public void SetSelected(bool set)
	{
		IsSelected = set;
		m_Image.sprite = (set ? m_SelectedSprite : m_DefaultSprite);
	}

	public void UpdateVisuals()
	{
		if (Data == null || Data.Levels.Count < 1)
		{
			if (m_CrownImage != null)
			{
				m_CrownImage.gameObject.SetActive(false);
			}
			m_Image.color = LOCKED_COLOR;
			return;
		}
		LevelData levelData = Data.Levels[0];
		if (levelData != null && levelData.IsUnlocked())
		{
			m_Image.color = UNLOCKED_COLOR;
		}
		else
		{
			m_Image.color = LOCKED_COLOR;
		}
		if (m_CrownImage != null)
		{
			m_CrownImage.gameObject.SetActive(Data.AreAllLevelsCompleted());
		}
	}

	protected override void HandleButtonClicked()
	{
		base.HandleButtonClicked();
		OnWorldRequested.Invoke(Data);
	}

	protected void HandleLevelUnlockEnabled()
	{
		UpdateVisuals();
	}

	private void HandleSaveLoaded()
	{
		UpdateVisuals();
	}
}
