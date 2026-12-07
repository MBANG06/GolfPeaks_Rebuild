using System;
using System.Collections.Generic;
using System.Linq;using System.Text;
[Serializable]
public class CreditsSection : ACreditsSection
{
	public List<CreditsEntry> Credits;

	public override string GetCredits()
	{
		List<CreditsEntry> list = Credits;
		if (SortAlphabetically)
		{
			list = Credits.OrderBy((CreditsEntry x) => x.Name).ToList();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			CreditsEntry creditsEntry = list[i];
			if (creditsEntry == null)
			{
				continue;
			}
			stringBuilder.AppendLine(creditsEntry.Name);
		}
		return stringBuilder.ToString();
	}
}
