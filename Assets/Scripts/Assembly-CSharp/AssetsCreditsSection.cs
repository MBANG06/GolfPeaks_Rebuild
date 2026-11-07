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
		return null;
	}
}
