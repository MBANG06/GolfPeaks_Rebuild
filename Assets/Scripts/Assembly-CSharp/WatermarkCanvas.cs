using TMPro;
using UnityEngine;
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

	private void PrepareVersionLabel()
	{
	}
}
