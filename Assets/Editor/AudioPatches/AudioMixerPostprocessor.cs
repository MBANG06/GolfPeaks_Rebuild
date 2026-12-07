using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AudioPatches.Editor
{
	public class AudioMixerPostprocessor : AssetPostprocessor
	{
		private static readonly Type AudioMixerEffectControllerType;
		private static readonly MethodInfo PreallocateGUIDsMethod;
		private static readonly MethodInfo GetAudioEffectNamesMethod;

		static AudioMixerPostprocessor()
		{
			Assembly editorAssembly = typeof(AssetPostprocessor).Assembly;
			AudioMixerEffectControllerType = editorAssembly.GetType("UnityEditor.Audio.AudioMixerEffectController", true);
			PreallocateGUIDsMethod = AudioMixerEffectControllerType.GetMethod("PreallocateGUIDs", BindingFlags.Public | BindingFlags.Instance);
			if (PreallocateGUIDsMethod == null)
			{
				Debug.LogError("AudioMixerEffectController.PreallocateGUIDs() method is missing in this version of Unity. Audio effect parameter values will be reset to default.");
			}

			Type mixerEffectDefinitionsType = editorAssembly.GetType("UnityEditor.Audio.MixerEffectDefinitions", true);
			GetAudioEffectNamesMethod = mixerEffectDefinitionsType.GetMethod("GetAudioEffectNames", BindingFlags.Public | BindingFlags.Static);
		}

		static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
		{
			if (PreallocateGUIDsMethod == null) return;

			bool printEffectNames = GetAudioEffectNamesMethod != null;

			foreach (string importedAsset in importedAssets)
			{
				if (importedAsset.EndsWith(".mixer"))
				{
					foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(importedAsset))
					{
						if (asset.GetType() == AudioMixerEffectControllerType)
						{
							if (printEffectNames)
							{
								printEffectNames = false;
								string[] effectNames = (string[])GetAudioEffectNamesMethod.Invoke(null, new object[0]);
								Debug.LogFormat("MixerEffectDefinitions.GetAudioEffectNames returns [{0}]", String.Join(", ", effectNames));
							}
							PreallocateGUIDsMethod.Invoke(asset, new object[0]);
							Debug.LogFormat("AudioMixerEffectController.PreallocateGUIDs has been called on {0}", asset);
							EditorUtility.SetDirty(asset);
						}
					}
				}
			}
		}
	}
}