using System;
using System.Collections.Generic;

[Serializable]
public class CreditsSection : ACreditsSection
{
	public List<CreditsEntry> Credits;

	public override string GetCredits()
	{
		return null;
	}
}
