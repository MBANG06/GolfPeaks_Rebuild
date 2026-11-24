using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLocalizedFontSettings", menuName = "Localization/New Localized Font Settings", order = 300)]
public class LocalizedFontSettings : ScriptableObject
{
	public TMP_FontAsset m_DefaultFont;

	public TMP_FontAsset m_RussianFont;

	public TMP_FontAsset m_JapaneseFont;

	public TMP_FontAsset m_ChineseFont;

	public TMP_FontAsset m_KoreanFont;

	public TMP_FontAsset GetFontAssetForCode(string code)
	{
		if (string.Equals(code, "ru-RU"))
		{
			return m_RussianFont;
		}
		if (string.Equals(code, "ja-JP"))
		{
			return m_JapaneseFont;
		}
		if (string.Equals(code, "zh-CN") || string.Equals(code, "zh-TW"))
		{
			return m_ChineseFont;
		}
		if (string.Equals(code, "ko-KR"))
		{
			return m_KoreanFont;
		}
		return m_DefaultFont;
	}
}
