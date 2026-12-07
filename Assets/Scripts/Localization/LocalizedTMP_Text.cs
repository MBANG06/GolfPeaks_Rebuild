using LSTools;
using TMPro;
using UnityEngine;
using System;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedTMP_Text : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_TMPText;

	[SerializeField]
	private string m_LocalizationKey;

	[SerializeField]
	private LocalizedFontSettings m_FontSettings;

	private readonly AEventBinder m_Binder = new AEventBinder();

	private bool m_DynamicLocalization = true;

	private void Awake()
	{
		FindReferences();
	}

	public void Start()
	{
		Localize();
		m_Binder.Bind(LocalizationManager.LocalizationChanged, new Action(Localize));
	}

	public void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public string GetText()
	{
		if (m_TMPText != null)
		{
			return m_TMPText.text;
		}
		return string.Empty;
	}

	public void SetText(string text, bool isKey)
	{
		if (isKey)
		{
			m_LocalizationKey = text;
			m_DynamicLocalization = true;
			Localize();
		}
		else
		{
			SetStaticText(text);
		}
	}

	public void SetKey(string key)
	{
		m_LocalizationKey = key;
		m_DynamicLocalization = true;
		Localize();
	}

	public void SetStaticText(string text)
	{
		FindReferences();
		m_DynamicLocalization = false;
		if (m_TMPText != null)
		{
			m_TMPText.text = text;
		}
		UpdateFont();
	}

	private void Localize()
	{
		FindReferences();
		UpdateFont();
		if (m_DynamicLocalization && m_TMPText != null)
		{
			m_TMPText.text = LocalizationManager.Localize(m_LocalizationKey);
		}
	}

	private void UpdateFont()
	{
		FindReferences();
		if (m_FontSettings != null && m_TMPText != null)
		{
			TMP_FontAsset fontAssetForCode = m_FontSettings.GetFontAssetForCode(LocalizationManager.Language);
			if (fontAssetForCode != null)
			{
				m_TMPText.font = fontAssetForCode;
			}
		}
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
		if (m_TMPText == null)
		{
			m_TMPText = GetComponent<TMP_Text>();
		}
	}
}