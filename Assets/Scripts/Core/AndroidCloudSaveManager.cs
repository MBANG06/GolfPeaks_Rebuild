using UnityEngine;
public class AndroidCloudSaveManager : ACloudSaveManager
{
	public override void Initialize()
	{
		CloudInitialized = true;
		LoadFinished = true;
	}

	public override void RequestSave()
	{
	}

	public override void UploadSave()
	{
	}

	public override void ShowCloudSaveUI()
	{
	}

	public override void DeleteSave()
	{
	}

	public Texture2D GetScreenshot()
	{
		return null;
	}
}
