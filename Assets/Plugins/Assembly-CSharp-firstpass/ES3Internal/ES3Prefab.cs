using System.Collections.Generic;
using UnityEngine;
using System;using ES3Types;
namespace ES3Internal
{
	public class ES3Prefab : MonoBehaviour
	{
		public long prefabId;

		public ES3RefIdDictionary localRefs;

		public void Awake()
		{
		}

		public long Get(UnityEngine.Object obj)
		{
			return 0L;
		}

		public long Add(UnityEngine.Object obj)
		{
			return 0L;
		}

		public Dictionary<long, long> GetReferences()
		{
			return null;
		}

		public void ApplyReferences(Dictionary<long, long> localToGlobal)
		{
		}

		public static long GetNewRefID()
		{
			return ES3ReferenceMgrBase.GetNewRefID();
		}
	}
}
