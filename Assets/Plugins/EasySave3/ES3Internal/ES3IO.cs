using System;
using System.IO;using System.Runtime.CompilerServices;using UnityEngine;
namespace ES3Internal
{
	public static class ES3IO
	{
		public enum ES3FileMode
		{
			Read = 0,
			Write = 1,
			Append = 2
		}

		public static DateTime GetTimestamp(string filePath)
		{
			return default;
		}

		public static string GetExtension(string path)
		{
			return Path.GetExtension(path);
		}

		public static void DeleteFile(string filePath)
		{
			if (File.Exists(filePath))
			{
				File.Delete(filePath);
			}
		}

		public static bool FileExists(string filePath)
		{
			return File.Exists(filePath);
		}

		public static void MoveFile(string sourcePath, string destPath)
		{
			File.Move(sourcePath, destPath);
		}

		public static void CopyFile(string sourcePath, string destPath)
		{
			File.Copy(sourcePath, destPath);
		}

		public static void CreateDirectory(string directoryPath)
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryPath);
		}

		public static bool DirectoryExists(string directoryPath)
		{
			return Directory.Exists(directoryPath);
		}

		public static string GetDirectoryName(string path)
		{
			return Path.GetDirectoryName(path);
		}

		public static string[] GetDirectories(string path, bool getFullPaths = true)
		{
			return null;
		}

		public static void DeleteDirectory(string directoryPath)
		{
			if (Directory.Exists(directoryPath))
			{
				Directory.Delete(directoryPath, recursive: true);
			}
		}

		public static string[] GetFiles(string path, bool getFullPaths = true)
		{
			return null;
		}

		public static byte[] ReadAllBytes(string path)
		{
			return File.ReadAllBytes(path);
		}

		public static void WriteAllBytes(string path, byte[] bytes)
		{
			File.WriteAllBytes(path, bytes);
		}

		public static void CommitBackup(ES3Settings settings)
		{
		}
	}
}
