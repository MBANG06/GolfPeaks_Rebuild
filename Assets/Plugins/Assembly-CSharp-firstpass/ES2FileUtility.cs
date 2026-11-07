using System.ComponentModel;
using System.IO;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ES2FileUtility
{
	public static void Delete(string path)
	{
		File.Delete(path);
	}

	public static bool Exists(string path)
	{
		return File.Exists(path);
	}

	public static void Move(string from, string to)
	{
		File.Move(from, to);
	}

	public static byte[] ReadAllBytes(string path)
	{
		return File.ReadAllBytes(path);
	}

	public static Stream CreateFileStream(string path, ES2Settings.ES2FileMode filemode, int bufferSize)
	{
		return null;
	}
}
