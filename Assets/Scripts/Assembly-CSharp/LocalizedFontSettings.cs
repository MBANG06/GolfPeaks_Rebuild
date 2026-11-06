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
		return null;
	}
}
