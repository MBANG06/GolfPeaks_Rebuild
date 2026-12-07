using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class P5Build
{
	private const string OutputPath = "_Reconstruction/tmp/GolfPeaks-rebuild.apk";
	private const string TestOutputPath = "_Reconstruction/tmp/GolfPeaks-rebuild-test.apk";
	private const string PackageId = "com.Afterburn.GolfPeaks";
	private const string TestPackageId = "com.Afterburn.GolfPeaks.test";
	private const string X64TestOutputPath = "_Reconstruction/tmp/GolfPeaks-x64test.apk";
	private const string X64TestPackageId = "com.Afterburn.GolfPeaks.x64test";
	private const string ExcludedScene = "LVL_Example.unity";

	public static void BuildArm64()
	{
		Build(OutputPath, PackageId);
	}

	public static void BuildArm64Test()
	{
		Build(TestOutputPath, TestPackageId);
	}

	public static void BuildX64Test()
	{
		Build(X64TestOutputPath, X64TestPackageId, true, AndroidArchitecture.X86_64);
	}

	public static void BuildProbe()
	{
		string scenePath = "Assets/_Probe/Probe.unity";
		Directory.CreateDirectory("Assets/_Probe");
		UnityEngine.SceneManagement.Scene scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
		UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, scenePath);
		AssetDatabase.Refresh();
		EditorBuildSettingsScene[] original = EditorBuildSettings.scenes;
		EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
		try
		{
			Build("_Reconstruction/tmp/GolfPeaks-probe.apk", "com.Afterburn.GolfPeaks.probe", false);
		}
		finally
		{
			EditorBuildSettings.scenes = original;
			if (AssetDatabase.IsValidFolder("Assets/_Probe"))
			{
				AssetDatabase.DeleteAsset("Assets/_Probe");
			}
		}
	}

	private static void Build(string outputPath, string packageId, bool useProjectScenes = true, AndroidArchitecture architecture = AndroidArchitecture.ARM64)
	{
		try
		{
			EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, packageId);
			PlayerSettings.bundleVersion = "3.63";
			PlayerSettings.Android.bundleVersionCode = 415;
			PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
			PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
			PlayerSettings.Android.targetArchitectures = architecture;
			PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
			PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.Android, Il2CppCompilerConfiguration.Release);
			PlayerSettings.stripEngineCode = true;
			PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Low);
			PlayerSettings.SplashScreen.show = false;
			PlayerSettings.SplashScreen.logos = new PlayerSettings.SplashScreenLogo[0];
			PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
			PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
			EditorUserBuildSettings.buildAppBundle = false;

			List<string> levels = new List<string>();
			if (useProjectScenes)
			{
				foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
				{
					if (!scene.enabled || scene.path.EndsWith(ExcludedScene, StringComparison.Ordinal))
					{
						continue;
					}
					levels.Add(scene.path);
				}
			}
			else
			{
				foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
				{
					if (scene.enabled)
					{
						levels.Add(scene.path);
					}
				}
			}
			EditorBuildSettingsScene[] originalScenes = EditorBuildSettings.scenes;
			EditorBuildSettings.scenes = ToScenes(levels);
			BuildReport report;
			string fullPath = Path.GetFullPath(outputPath);
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
				report = BuildPipeline.BuildPlayer(levels.ToArray(), fullPath, BuildTarget.Android, BuildOptions.None);
			}
			finally
			{
				EditorBuildSettings.scenes = originalScenes;
			}
			Debug.Log("Android build result: " + report.summary.result + " size=" + report.summary.totalSize + " errors=" + report.summary.totalErrors + " output=" + fullPath);
			EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
		}
		catch (Exception ex)
		{
			Debug.LogError("Android build exception: " + ex);
			EditorApplication.Exit(1);
		}
	}

	private static EditorBuildSettingsScene[] ToScenes(List<string> levels)
	{
		EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[levels.Count];
		for (int i = 0; i < levels.Count; i++)
		{
			scenes[i] = new EditorBuildSettingsScene(levels[i], true);
		}
		return scenes;
	}
}
