using UnityEngine;

[CreateAssetMenu(fileName = "AndroidVersionData", menuName = "CICD/AndroidVersionData", order = 1)]
public class GitData : ScriptableObject
{
	public string CommitHash;

	public GitData()
	{
		CommitHash = "";
	}
}