using TMPro;
using UnityEngine;
using System;
using System.Text;
public class WatermarkCanvas : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_VersionLabel;

	[SerializeField]
	private GitData VersionData;

	private const string GAME_NAME = "Railbound";

	private const string DEMO_TEXT = " BETA";

	private const string VERSION_FORMAT = " v";

	private const int HASH_LEN = 8;

	public void Initialize()
	{
		PrepareVersionLabel();
	}

	public void PrepareVersionLabel()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GAME_NAME + VERSION_FORMAT);
		stringBuilder.Append(Application.version);
		stringBuilder.Append(string.Concat(" (", VersionData.CommitHash.Substring(0, Math.Min(HASH_LEN, VersionData.CommitHash.Length)), ")"));
		m_VersionLabel.text = stringBuilder.ToString();
	}
}
