using System;
using System.Collections.Generic;
using System.Linq;using System.Text;
[Serializable]
public class AssetsCreditsSection : ACreditsSection
{
	public List<AssetCreditsEntry> Credits;

	private const string LINE_HEIGHT_START = "<line-height=50%>";

	private const string LINE_HEIGHT_END = "</line-height>";

	private const string SIZE_START = "<size=70%>";

	private const string SIZE_END = "</size>";

	public override string GetCredits()
	{
		List<AssetCreditsEntry> list = Credits;
		if (SortAlphabetically)
		{
			list = Credits.OrderBy((AssetCreditsEntry x) => x.Name).ToList();
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			AssetCreditsEntry assetCreditsEntry = list[i];
			if (assetCreditsEntry == null)
			{
				continue;
			}
			stringBuilder.Append(LINE_HEIGHT_START);
			stringBuilder.Append(assetCreditsEntry.Name);
			if (!string.IsNullOrEmpty(assetCreditsEntry.AssetLink))
			{
				stringBuilder.AppendFormat("{0}{1}{2}{3}{4}", SIZE_START, CreditsData.ITALICS_START, assetCreditsEntry.AssetLink, CreditsData.ITALICS_END, SIZE_END);
			}
			stringBuilder.AppendLine(LINE_HEIGHT_END);
		}
		return stringBuilder.ToString();
	}
}
