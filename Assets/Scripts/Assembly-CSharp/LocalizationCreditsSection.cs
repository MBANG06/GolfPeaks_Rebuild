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
		return null;
	}
}
