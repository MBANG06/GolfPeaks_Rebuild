using LSTools;
using System;using System.Runtime.CompilerServices;using GooglePlayGames;using GooglePlayGames.BasicApi;using Rewired;using UnityEngine;
public class PlatformManager : AModule
{
	public ACloudSaveManager CloudSaveManager;

	public const string IPAD = "iPad";

	public static bool IsHorizontal { get; private set; }

	public bool IsDesktop 	{
		get
		{
			return false;
		}
	}

	public static bool IsMobile 	{
		get
		{
			return true;
		}
	}

	public static bool IsTablet 	=> false;
	public bool IsEditorOrNotMobile 	{
		get
		{
			return Application.isEditor;
		}
	}

	public bool IsDevelopmentBuildOrEditor 	{
		get
		{
			if (Debug.isDebugBuild)
			{
				return true;
			}
			return Application.isEditor;
		}
	}

	public bool IsSteamDeck 	{
		get
		{
			return false;
		}
	}

	public static bool WidescreenPhoneCheck 	=> false;
	protected override void HandleInitialization()
	{
		InitializeScreen();
		if (!Application.isEditor)
		{
			InitializeAndroid();
		}
	}

	protected override void HandleUninitialization()
	{
		bool isEditor = Application.isEditor;
	}

	private void Update()
	{
		bool isEditor = Application.isEditor;
	}

	private void InitializeScreen()
	{
	}

	public static bool CheckHorizontal()
	{
		return false;
	}

	private static float DeviceDiagonalSizeInInches()
	{
		return 0f;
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
}
