using System;
using System.Collections;
using System.Collections.Generic;
using LSTools;
using UnityEngine;
using UnityEngine.UI;

public class UILevelButton : UIGolfButton
{
	public readonly AEvent<LevelData> OnLevelRequested;

	[SerializeField]
	private Image m_FlagImage;

	[SerializeField]
	private Image m_BonusImage;

	[SerializeField]
	private Image m_BGImage;

	[SerializeField]
	private RawImage m_ThumbnailImage;

	[SerializeField]
	private Image m_FogImage;

	[SerializeField]
	private Image m_LastPlayedImage;

	[SerializeField]
	private Image m_InvalidInputImage;

	public LevelData Level { get; private set; }

	public bool IsUnlocked { get; private set; }

	private Coroutine m_InvalidColorFlashCoroutine;

	private new readonly AEventBinder m_Binder;

	private static readonly Color UNLOCKED_COLOR = new Color(1f, 1f, 1f, 1f);

	private static readonly Color LOCKED_COLOR = new Color(0f, 0f, 0.1f, 0.5f);

	private const float COLOR_FLASH_DURATION = 0.3f;

	private static readonly Color INVALID_INPUT_COLOR = new Color(1f, 0.3f, 0.3f, 0.5f);

	private OptionsManager m_Options;

	public override void Initialize()
	{
		base.Initialize();
		if (m_FlagImage != null)
		{
			m_FlagImage.gameObject.SetActive(value: false);
		}
		if (m_BonusImage != null)
		{
			m_BonusImage.gameObject.SetActive(value: false);
		}
		if (m_LastPlayedImage != null)
		{
			m_LastPlayedImage.gameObject.SetActive(value: false);
		}
		if (m_InvalidInputImage != null)
		{
			m_InvalidInputImage.color = new Color(INVALID_INPUT_COLOR.r, INVALID_INPUT_COLOR.g, INVALID_INPUT_COLOR.b, 0f);
			m_InvalidInputImage.gameObject.SetActive(value: true);
		}
		if (GolfManager.Instance != null)
		{
			m_Options = GolfManager.Instance.Options;
		}
	}

	private void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public void SetLevel(LevelData data)
	{
		Level = data;
		if (data != null)
		{
			UpdateLevelVisuals();
			if (GolfManager.Instance != null)
			{
				m_Binder.Bind(GolfManager.Instance.OnDebugLevelUnlockEnabled, HandleLevelUnlockToggleEnabled);
				if (GolfManager.Instance.Save != null)
				{
					m_Binder.Bind(GolfManager.Instance.Save.OnSaveLoaded, HandleSaveLoaded);
				}
			}
		}
	}

	protected override void HandleButtonClicked()
	{
		if (IsUnlocked)
		{
			base.HandleButtonClicked();
			OnLevelRequested.Invoke(Level);
			return;
		}
		GolfManager.PlaySFX(ESFXType.ButtonInvalid);
		OnClicked.Invoke();
		if (GolfManager.Instance != null && GolfManager.Instance.Vibrations != null)
		{
			GolfManager.Instance.Vibrations.MediumImpact();
		}
		FlashInvalidColor();
	}

	protected void HandleLevelUnlockToggleEnabled()
	{
		UpdateLevelVisuals();
	}

	protected bool UpdateLevelVisuals()
	{
		if (Level != null)
		{
			IsUnlocked = Level.IsUnlocked();
			if (Level != null && m_ThumbnailImage != null)
			{
				m_ThumbnailImage.texture = Level.Thumbnail;
				m_ThumbnailImage.color = (IsUnlocked ? UNLOCKED_COLOR : LOCKED_COLOR);
			}
			WorldPaletteData palette = Level.GetPalette();
			if (palette != null)
			{
				if (m_BGImage != null)
				{
					m_BGImage.color = palette.BackgroundColor;
				}
				if (m_FogImage != null)
				{
					m_FogImage.color = palette.BackgroundColor;
				}
			}
			if (m_FlagImage != null)
			{
				bool active = IsUnlocked && GolfManager.Instance != null && GolfManager.Instance.Save != null && GolfManager.Instance.Save.IsLevelCompleted(Level);
				m_FlagImage.gameObject.SetActive(active);
			}
			if (m_BonusImage != null && Level.ParentWorld != null && Level.ParentWorld.BonusLevels != null)
			{
				bool active2 = Level.ParentWorld.BonusLevels.Contains(Level);
				m_BonusImage.gameObject.SetActive(active2);
				if (!IsUnlocked)
				{
					m_BonusImage.color = new Color(1f, 1f, 1f, 0.5f);
				}
			}
			if (m_LastPlayedImage != null)
			{
				bool active3 = IsUnlocked && GolfManager.Instance != null && GolfManager.Instance.Save != null && GolfManager.Instance.Save.LastPlayedLevel == Level.GetDisplayName();
				m_LastPlayedImage.gameObject.SetActive(active3);
			}
		}
		return IsUnlocked;
	}

	public void FlashInvalidColor()
	{
		if (m_InvalidInputImage == null)
		{
			return;
		}
		if (m_InvalidColorFlashCoroutine != null)
		{
			StopCoroutine(m_InvalidColorFlashCoroutine);
		}
		m_InvalidColorFlashCoroutine = StartCoroutine(HandleFlashingInvalidColor());
	}

	private IEnumerator HandleFlashingInvalidColor()
	{
		float timer = 0f;
		Color startColor = INVALID_INPUT_COLOR;
		startColor.a = 0f;
		while (timer < COLOR_FLASH_DURATION)
		{
			float num = timer / COLOR_FLASH_DURATION;
			float t = Mathf.Clamp01(Mathf.Sin(num * 3.14159274f));
			m_InvalidInputImage.color = Color.Lerp(startColor, INVALID_INPUT_COLOR, t);
			timer += Time.deltaTime;
			yield return null;
		}
		m_InvalidInputImage.color = startColor;
		m_InvalidColorFlashCoroutine = null;
	}

	private void HandleSaveLoaded()
	{
		UpdateLevelVisuals();
	}

	public UILevelButton()
	{
		OnLevelRequested = new AEvent<LevelData>();
		m_Binder = new AEventBinder();
	}
}
