using LSTools;

public class PlatformManager : AModule
{
	public ACloudSaveManager CloudSaveManager;

	public const string IPAD = "iPad";

	public static bool IsHorizontal { get; private set; }

	public bool IsDesktop => false;

	public static bool IsMobile => false;

	public static bool IsTablet => false;

	public bool IsEditorOrNotMobile => false;

	public bool IsDevelopmentBuildOrEditor => false;

	public bool IsSteamDeck => false;

	public static bool WidescreenPhoneCheck => false;

	protected override void HandleInitialization()
	{
	}

	protected override void HandleUninitialization()
	{
	}

	private void Update()
	{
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
