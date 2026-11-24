using UnityEngine;

[CreateAssetMenu(fileName = "PatchNotes", menuName = "GolfPeaks/New Patch Notes", order = 200)]
public class PatchNotesData : ScriptableObject
{
	public int VersionNumber;

	[Multiline(20)]
	public string Notes;

	[Multiline(5)]
	public string KnownIssues;

	public PatchNotesData()
	{
		VersionNumber = 1;
		Notes = string.Empty;
		KnownIssues = string.Empty;
	}
}