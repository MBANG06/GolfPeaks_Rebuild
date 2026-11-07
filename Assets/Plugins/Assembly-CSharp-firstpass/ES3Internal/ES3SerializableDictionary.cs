using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.CompilerServices;
namespace ES3Internal
{
	[Serializable]
	public abstract class ES3SerializableDictionary<TKey, TVal> : IEnumerable, IEnumerable<KeyValuePair<TKey, TVal>>
	{
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TVal>>, IEnumerator, IDisposable
		{
			private readonly ES3SerializableDictionary<TKey, TVal> _Dictionary;

			private int _Index;

			private KeyValuePair<TKey, TVal> _Current;

			public KeyValuePair<TKey, TVal> Current 			=> default;
			object IEnumerator.Current => null;

			public Enumerator(ES3SerializableDictionary<TKey, TVal> dictionary)
			{
				_Dictionary = null;
				_Index = 0;
				_Current = default;
			}

			public bool MoveNext()
			{
				return false;
			}

			void IEnumerator.Reset()
			{
			}

			public void Dispose()
			{
			}
		}

		[SerializeField]
		private List<TKey> _Keys;

		[SerializeField]
		private List<TVal> _Values;

		public List<TKey> Keys 		{
			get
			{
				return _Keys;
			}
		}

		public List<TVal> Values 		{
			get
			{
				return _Values;
			}
		}

		public int Count 		=> 0;
		public TVal this[TKey key]
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		protected abstract bool KeysAreEqual(TKey a, TKey b);

		protected abstract bool ValuesAreEqual(TVal a, TVal b);

		public void Add(TKey key, TVal value)
		{
		}

		public bool TryGetValue(TKey key, out TVal val)
		{
			val = default;
			return false;
		}

		public bool TryGetKey(TVal value, out TKey key)
		{
			key = default;
			return false;
		}

		public bool ContainsKey(TKey key)
		{
			return false;
		}

		public bool ContainsValue(TVal value)
		{
			return false;
		}

		public void Remove(TKey key)
		{
		}

		public int RemoveNullKeys()
		{
			return 0;
		}

		public int RemoveNullValues()
		{
			return 0;
		}

		public bool ChangeKey(TKey oldId, TKey newId)
		{
			return false;
		}

		private int FindKeyIndex(TKey key)
		{
			return 0;
		}

		private int FindValueIndex(TVal value)
		{
			return 0;
		}

		private void Insert(TKey key, TVal value)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		IEnumerator<KeyValuePair<TKey, TVal>> IEnumerable<KeyValuePair<TKey, TVal>>.GetEnumerator()
		{
			return null;
		}
	}
}
