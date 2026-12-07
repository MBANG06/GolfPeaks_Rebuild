using System;
using LSTools;
using UnityEngine;

public class PlatformManager : AModule
{
	public ACloudSaveManager CloudSaveManager;

	public const string IPAD = "iPad";

	public static bool IsHorizontal { get; private set; }

	public bool IsDesktop => false;

	public static bool IsMobile => true;

	public static bool IsTablet => !Application.isEditor && DeviceDiagonalSizeInInches() >= 7.5f;

	public bool IsEditorOrNotMobile => Application.isEditor;

	public bool IsDevelopmentBuildOrEditor => Debug.isDebugBuild || Application.isEditor;

	public bool IsSteamDeck => false;

	public static bool WidescreenPhoneCheck => Screen.height > 0 && (float)Screen.width / (float)Screen.height < 0.56f;

	protected override void HandleInitialization()
	{
		InitializeScreen();
		if (Application.isEditor)
		{
			if (CloudSaveManager != null)
			{
				CloudSaveManager.LoadFinished = true;
			}
		}
		else
		{
			InitializeAndroid();
		}
	}

	protected override void HandleUninitialization()
	{
		if (!Application.isEditor)
		{
			UninitializeAndroid();
		}
	}

	private void Update()
	{
		if (!Application.isEditor)
		{
			UpdateAndroid();
		}
	}

	private void InitializeScreen()
	{
		IsHorizontal = (Application.isEditor ? (Screen.width >= Screen.height) : (DeviceDiagonalSizeInInches() >= 7.5f));
		if (!IsHorizontal)
		{
			Screen.orientation = ScreenOrientation.Portrait;
			return;
		}
		Screen.orientation = ScreenOrientation.LandscapeRight;
		Screen.orientation = ScreenOrientation.AutoRotation;
		Screen.autorotateToLandscapeLeft = true;
		Screen.autorotateToLandscapeRight = true;
		Screen.autorotateToPortrait = false;
		Screen.autorotateToPortraitUpsideDown = false;
	}

	public void RefreshEditorScreen()
	{
		if (Application.isEditor)
		{
			InitializeScreen();
		}
	}

	public static bool CheckHorizontal()
	{
		return Application.isEditor ? (Screen.width >= Screen.height) : (DeviceDiagonalSizeInInches() >= 7.5f);
	}

	internal static float DeviceDiagonalSizeInInches()
	{
		float dpi = Screen.dpi;
		if (dpi == 0f)
		{
			dpi = 72f;
		}
		float num = (float)Screen.width / dpi;
		float num2 = (float)Screen.height / dpi;
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	private void InitializeSteam()
	{
	}

	private void UpdateSteam()
	{
	}

	private void UninitializeSteam()
	{
	}

	public bool IsSteamInitialized()
	{
		return false;
	}

	private void InitializeIOS()
	{
	}

	private void UpdateIOS()
	{
	}

	private void UninitializeIOS()
	{
	}

	private void InitializeAndroid()
	{
		if (CloudSaveManager != null)
		{
			CloudSaveManager.Initialize();
		}
	}

	private void UpdateAndroid()
	{
	}

	private void UninitializeAndroid()
	{
	}

	private void OnApplicationQuit()
	{
	}

	public PlatformManager()
	{
		CloudSaveManager = new AndroidCloudSaveManager();
	}
}
