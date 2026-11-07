using System;
using System.Collections.Generic;
using UnityEngine;
using ES3Types;
namespace ES3Internal
{
	[Serializable]
	[DisallowMultipleComponent]
	public abstract class ES3ReferenceMgrBase : MonoBehaviour
	{
		public const string referencePropertyName = "_ES3Ref";

		private static ES3ReferenceMgrBase _current;

		private static System.Random rng;

		[HideInInspector]
		public bool openReferences;

		[HideInInspector]
		public bool openPrefabs;

		[SerializeField]
		public ES3IdRefDictionary idRef;

		public List<ES3Prefab> prefabs;

		public static ES3ReferenceMgrBase Current => null;

		public bool IsInitialised => false;

		public void Awake()
		{
		}

		public void Merge(ES3ReferenceMgrBase otherMgr)
		{
		}

		public long Get(UnityEngine.Object obj)
		{
			return 0L;
		}

		public UnityEngine.Object Get(long id)
		{
			return null;
		}

		public ES3Prefab GetPrefab(long id)
		{
			return null;
		}

		public long GetPrefab(ES3Prefab prefab)
		{
			return 0L;
		}

		public long Add(UnityEngine.Object obj)
		{
			return 0L;
		}

		public void Add(UnityEngine.Object obj, long id)
		{
		}

		public void AddPrefab(ES3Prefab prefab)
		{
		}

		public void Remove(UnityEngine.Object obj)
		{
		}

		public void Remove(long referenceID)
		{
		}

		public bool Contains(UnityEngine.Object obj)
		{
			return false;
		}

		public bool Contains(long referenceID)
		{
			return false;
		}

		internal static long GetNewRefID()
		{
			return 0L;
		}
	}
}
