using System;

[Serializable]
public abstract class ACreditsSection
{
	public string SectionKey;

	public bool SortAlphabetically;

	public abstract string GetCredits();
}
