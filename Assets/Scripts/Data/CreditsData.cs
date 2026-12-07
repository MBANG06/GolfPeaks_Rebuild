using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class CustomCreditsSection
{
	public string SectionTitle;

	public bool TitleIsLocalizationKey;

	[TextArea(3, 12)]
	public string Content;
}

[CreateAssetMenu(fileName = "NewCreditsData", menuName = "GolfPeaks/New Credits Data", order = 3)]
public class CreditsData : ScriptableObject
{
	[Header("Manual Custom Credits")]
	public bool UseCustomCredits;

	public List<CustomCreditsSection> CustomSections = new List<CustomCreditsSection>();

	public string CustomFooterText;

	public bool CustomFooterIsLocalizationKey;

	public bool ShowSpecialLevelButton = true;

	[Header("Default Credits Sections")]
	public CreditsSection Developers;

	public CreditsSection Music;

	public CreditsSection Sound;

	public CreditsSection Tools;

	public CreditsSection AdditionalProduction;

	public CreditsSection AdditionalArt;

	public CreditsSection PromoArt;

	public LocalizationCreditsSection Localization;

	public CreditsSection Testers;

	public CreditsSection Special;

	public CreditsSection Cats;

	public AssetsCreditsSection Assets;

	public CreditsEntry AndYou;

	public const string ITALICS_START = "<i>";

	public const string ITALICS_END = "</i>";

	public string GetAllCredits()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (UseCustomCredits)
		{
			if (CustomSections != null)
			{
				for (int i = 0; i < CustomSections.Count; i++)
				{
					CustomCreditsSection section = CustomSections[i];
					if (section == null)
					{
						continue;
					}
					if (!string.IsNullOrEmpty(section.SectionTitle))
					{
						string title = section.TitleIsLocalizationKey ? LocalizationManager.Localize(section.SectionTitle) : section.SectionTitle;
						stringBuilder.AppendLine(title);
					}
					if (!string.IsNullOrEmpty(section.Content))
					{
						stringBuilder.AppendLine(section.Content);
					}
				}
			}
			return stringBuilder.ToString();
		}
		if (Developers != null) stringBuilder.Append(Developers.GetCredits());
		if (Music != null) stringBuilder.Append(Music.GetCredits());
		if (Sound != null) stringBuilder.Append(Sound.GetCredits());
		if (Tools != null) stringBuilder.Append(Tools.GetCredits());
		if (AdditionalProduction != null) stringBuilder.Append(AdditionalProduction.GetCredits());
		if (AdditionalArt != null) stringBuilder.Append(AdditionalArt.GetCredits());
		if (PromoArt != null) stringBuilder.Append(PromoArt.GetCredits());
		if (Localization != null) stringBuilder.Append(Localization.GetCredits());
		if (Testers != null) stringBuilder.Append(Testers.GetCredits());
		if (Special != null) stringBuilder.Append(Special.GetCredits());
		if (Cats != null) stringBuilder.Append(Cats.GetCredits());
		if (Assets != null) stringBuilder.Append(Assets.GetCredits());
		return stringBuilder.ToString();
	}
}
