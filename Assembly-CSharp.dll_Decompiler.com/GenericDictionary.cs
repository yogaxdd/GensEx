using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GenericDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
{
	[Serializable]
	private struct KeyValuePair(TKey Key, TValue Value)
	{
		public TKey Key = Key;

		public TValue Value = Value;
	}

	[SerializeField]
	private List<KeyValuePair> list = new List<KeyValuePair>();

	[SerializeField]
	private Dictionary<TKey, int> indexByKey = new Dictionary<TKey, int>();

	[SerializeField]
	[HideInInspector]
	private Dictionary<TKey, TValue> dict = new Dictionary<TKey, TValue>();

	[SerializeField]
	[HideInInspector]
	private bool keyCollision;

	public TValue this[TKey key]
	{
		get
		{
			return dict[key];
		}
		set
		{
			dict[key] = value;
			if (indexByKey.ContainsKey(key))
			{
				int index = indexByKey[key];
				list[index] = new KeyValuePair(key, value);
			}
			else
			{
				list.Add(new KeyValuePair(key, value));
				indexByKey.Add(key, list.Count - 1);
			}
		}
	}

	public ICollection<TKey> Keys => dict.Keys;

	public ICollection<TValue> Values => dict.Values;

	public int Count => dict.Count;

	public bool IsReadOnly { get; set; }

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		dict.Clear();
		indexByKey.Clear();
		keyCollision = false;
		for (int i = 0; i < list.Count; i++)
		{
			TKey key = list[i].Key;
			if (key != null && !ContainsKey(key))
			{
				dict.Add(key, list[i].Value);
				indexByKey.Add(key, i);
			}
			else
			{
				keyCollision = true;
			}
		}
	}

	public void Add(TKey key, TValue value)
	{
		dict.Add(key, value);
		list.Add(new KeyValuePair(key, value));
		indexByKey.Add(key, list.Count - 1);
	}

	public bool ContainsKey(TKey key)
	{
		return dict.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		if (dict.Remove(key))
		{
			int num = indexByKey[key];
			list.RemoveAt(num);
			UpdateIndexes(num);
			indexByKey.Remove(key);
			return true;
		}
		return false;
	}

	private void UpdateIndexes(int removedIndex)
	{
		for (int i = removedIndex; i < list.Count; i++)
		{
			TKey key = list[i].Key;
			indexByKey[key]--;
		}
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return dict.TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<TKey, TValue> pair)
	{
		Add(pair.Key, pair.Value);
	}

	public void Clear()
	{
		dict.Clear();
		list.Clear();
		indexByKey.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TValue> pair)
	{
		if (dict.TryGetValue(pair.Key, out var value))
		{
			return EqualityComparer<TValue>.Default.Equals(value, pair.Value);
		}
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentException("The array cannot be null.");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("The starting array index cannot be negative.");
		}
		if (array.Length - arrayIndex < dict.Count)
		{
			throw new ArgumentException("The destination array has fewer elements than the collection.");
		}
		foreach (KeyValuePair<TKey, TValue> item in dict)
		{
			array[arrayIndex] = item;
			arrayIndex++;
		}
	}

	public bool Remove(KeyValuePair<TKey, TValue> pair)
	{
		if (dict.TryGetValue(pair.Key, out var value) && EqualityComparer<TValue>.Default.Equals(value, pair.Value))
		{
			return Remove(pair.Key);
		}
		return false;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return dict.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return dict.GetEnumerator();
	}
}
