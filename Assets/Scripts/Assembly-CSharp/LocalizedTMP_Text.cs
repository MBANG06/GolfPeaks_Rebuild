using LSTools;
using TMPro;
using UnityEngine;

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
	}

	public void Start()
	{
	}

	public void OnDestroy()
	{
	}

	public string GetText()
	{
		return null;
	}

	public void SetText(string text, bool isKey)
	{
	}

	public void SetKey(string key)
	{
	}

	public void SetStaticText(string text)
	{
	}

	private void Localize()
	{
	}

	private void UpdateFont()
	{
	}

	private void OnValidate()
	{
	}

	private void FindReferences()
	{
	}
}
