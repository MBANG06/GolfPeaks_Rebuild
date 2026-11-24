using System;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;
using GooglePlayGames;using UnityEngine.SocialPlatforms;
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

	private void OpenSave(Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
	{
	}

	private void OnSavedGameOpenedToSave(SavedGameRequestStatus status, ISavedGameMetadata metadata)
	{
	}

	public Texture2D GetScreenshot()
	{
		return null;
	}

	public void OnSavedGameWritten(SavedGameRequestStatus status, ISavedGameMetadata game)
	{
	}

	private void OnSavesShown(SelectUIStatus status, ISavedGameMetadata metadata)
	{
	}

	private void OnSavedGameOpenedToRead(SavedGameRequestStatus status, ISavedGameMetadata metadata)
	{
	}

	private void TryToLoadCloudsave(SavedGameRequestStatus status, byte[] data)
	{
	}

	private void OnSavedGameOpenedToDelete(SavedGameRequestStatus status, ISavedGameMetadata metadata)
	{
	}
}
