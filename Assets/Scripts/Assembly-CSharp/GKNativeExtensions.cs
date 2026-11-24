using System;
using AOT;
using System.Runtime.InteropServices;
using UnityEngine;
public class GKNativeExtensions
{
	private static bool isInited;

	private static bool isRunningFetchGames;

	private static bool isRunningDeleteGame;

	private static bool isRunningSaveGame;

	private static bool isRunningLoadGame;

	private static bool isRunningResolveConflicts;

	private static Action<SavedGameDataGameCenter[]> fetchGamesCallback;

	private static Action<SavedGameDataGameCenter[]> conflictCallback;

	private static Action<SavedGameDataGameCenter> saveCallback;

	private static Action<SavedGameDataGameCenter> modifiedCallback;

	private static Action<bool> deleteCallback;

	private static Action<bool> resolveConflictCallback;

	private static Action<byte[]> loadCallback;

	[MonoPInvokeCallback(typeof(savedGamesCallbackDelegate))]
	private static void fetchSavesCompleteCalled(IntPtr games, uint length)
	{
		isRunningFetchGames = false;
		Debug.Log("Save Length: " + length.ToString());
		SavedGameDataGameCenter[] array = new SavedGameDataGameCenter[length];
		for (uint num = 0u; num < length; num++)
		{
			array[num] = (SavedGameDataGameCenter)Marshal.PtrToStructure(games, typeof(SavedGameDataGameCenter));
			games = new IntPtr(games.ToInt64() + Marshal.SizeOf(typeof(SavedGameDataGameCenter)));
		}
		fetchGamesCallback(array);
	}

	[MonoPInvokeCallback(typeof(savedGamesCallbackDelegate))]
	private static void conflictCallbackCalled(IntPtr games, uint length)
	{
		Debug.Log("Save Length: " + length.ToString());
		SavedGameDataGameCenter[] array = new SavedGameDataGameCenter[length];
		for (uint num = 0u; num < length; num++)
		{
			array[num] = (SavedGameDataGameCenter)Marshal.PtrToStructure(games, typeof(SavedGameDataGameCenter));
			games = new IntPtr(games.ToInt64() + Marshal.SizeOf(typeof(SavedGameDataGameCenter)));
		}
		conflictCallback(array);
	}

	[MonoPInvokeCallback(typeof(boolCallbackDelegate))]
	private static void resolveConflictCallbackCalled(bool success)
	{
		isRunningResolveConflicts = false;
		resolveConflictCallback(success);
	}

	[MonoPInvokeCallback(typeof(savedGameCallbackDelegate))]
	private static void modifiedCallbackCalled(IntPtr savePtr)
	{
		if (modifiedCallback == null)
		{
			Debug.Log("Save complete called but there's no callback registered yet.");
			return;
		}
		modifiedCallback((SavedGameDataGameCenter)Marshal.PtrToStructure(savePtr, typeof(SavedGameDataGameCenter)));
	}

	[MonoPInvokeCallback(typeof(savedGameCallbackDelegate))]
	private static void saveCompleteCalled(IntPtr savePtr)
	{
		isRunningSaveGame = false;
		if (saveCallback == null)
		{
			Debug.Log("Save complete called but there's no callback registered yet.");
			return;
		}
		if (savePtr == IntPtr.Zero)
		{
			saveCallback(null);
			return;
		}
		saveCallback((SavedGameDataGameCenter)Marshal.PtrToStructure(savePtr, typeof(SavedGameDataGameCenter)));
	}

	[MonoPInvokeCallback(typeof(boolCallbackDelegate))]
	private static void deleteCompleteCalled(bool success)
	{
		isRunningDeleteGame = false;
		deleteCallback(success);
	}

	[MonoPInvokeCallback(typeof(byteArrayPtrCallbackDelegate))]
	private static void loadCompleteCalled(IntPtr dataPtr, int length)
	{
		isRunningLoadGame = false;
		byte[] array = new byte[length];
		Marshal.Copy(dataPtr, array, 0, length);
		loadCallback(array);
	}

	public static void GKInit(Action<SavedGameDataGameCenter[]> conflictCallback, Action<SavedGameDataGameCenter> modifiedCallback)
	{
		if (isInited)
		{
			conflictCallback(null);
			return;
		}
		GKNativeExtensions.conflictCallback = conflictCallback;
		GKNativeExtensions.modifiedCallback = modifiedCallback;
		isInited = true;
	}

	public static void GKFetchSavedGames(Action<SavedGameDataGameCenter[]> callback)
	{
		if (isRunningFetchGames)
		{
			callback(null);
			return;
		}
		fetchGamesCallback = callback;
		isRunningFetchGames = true;
	}

	public static void GKResolveConflicts(SavedGameDataGameCenter[] sgData, byte[] saveArray, Action<bool> callback)
	{
		if (isRunningResolveConflicts)
		{
			callback(false);
			return;
		}
		resolveConflictCallback = callback;
		isRunningResolveConflicts = true;
		Debug.Log(sgData.Length);
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SavedGameDataGameCenter)) * sgData.Length);
		long num = intPtr.ToInt64();
		for (int i = 0; i < sgData.Length; i++)
		{
			Marshal.StructureToPtr(sgData[i], new IntPtr(num), false);
			num += Marshal.SizeOf(typeof(SavedGameDataGameCenter));
		}
	}

	public static void GKDeleteGame(string savedGame, Action<bool> callback)
	{
		if (isRunningDeleteGame)
		{
			callback(false);
			return;
		}
		deleteCallback = callback;
		isRunningDeleteGame = true;
	}

	public static void GKSaveGame(byte[] data, string savedGameName, Action<SavedGameDataGameCenter> callback)
	{
		if (isRunningSaveGame)
		{
			callback(null);
			return;
		}
		saveCallback = callback;
		isRunningSaveGame = true;
		Debug.Log("SaveName: " + savedGameName);
	}

	public static void GKLoadGame(SavedGameDataGameCenter savedGame, Action<byte[]> savedDataCallback)
	{
		if (isRunningLoadGame)
		{
			savedDataCallback(null);
			return;
		}
		loadCallback = savedDataCallback;
		isRunningLoadGame = true;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(savedGame));
		Marshal.StructureToPtr(savedGame, intPtr, false);
	}
}
