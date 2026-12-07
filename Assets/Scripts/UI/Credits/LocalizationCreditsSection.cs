using System;
using System.Collections.Generic;
using System.Linq;using System.Text;
[Serializable]
public class LocalizationCreditsSection : ACreditsSection
{
	public List<LocalizationCreditsEntry> Credits;

	private const string LANGUAGE_NAME_KEY = "language_name_en";

	public override string GetCredits()
	{
		List<LocalizationCreditsEntry> list = Credits;
		if (SortAlphabetically)
		{
			list = Credits.OrderBy((LocalizationCreditsEntry x) => x.Name).ToList();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			LocalizationCreditsEntry localizationCreditsEntry = list[i];
			if (localizationCreditsEntry == null)
			{
				continue;
			}
			stringBuilder.Append(localizationCreditsEntry.Name);
			if (string.IsNullOrEmpty(localizationCreditsEntry.LanguageKey))
			{
				stringBuilder.AppendLine();
				continue;
			}
			string value = string.Empty;
			Dictionary<string, string> language = LocalizationManager.GetLanguage(localizationCreditsEntry.LanguageKey);
			if (language != null)
			{
				language.TryGetValue(LANGUAGE_NAME_KEY, out value);
			}
			stringBuilder.AppendFormat(" - {0}{1}{2}\n", CreditsData.ITALICS_START, value, CreditsData.ITALICS_END);
		}
		return stringBuilder.ToString();
	}
}
