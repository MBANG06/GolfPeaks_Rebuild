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

	private AEventBinder m_Binder;

	private bool m_DynamicLocalization;

	private void Awake()
	{
		FindReferences();
	}

	public void Start()
	{
	}

	public void OnDestroy()
	{
		m_Binder.Unbind();
	}

	public string GetText()
	{
		return null;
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
		m_DynamicLocalization = false;
		m_TMPText.text = text;
		UpdateFont();
	}

	private void Localize()
	{
	}

	private void UpdateFont()
	{
	}

	private void OnValidate()
	{
		FindReferences();
	}

	private void FindReferences()
	{
	}
}
