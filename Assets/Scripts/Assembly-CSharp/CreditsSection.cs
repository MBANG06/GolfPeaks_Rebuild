using System;
using System.Collections.Generic;
using System.Linq;using System.Text;
[Serializable]
public class CreditsSection : ACreditsSection
{
	public List<CreditsEntry> Credits;

	public override string GetCredits()
	{
		return null;
	}
}
