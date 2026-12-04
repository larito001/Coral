using System;
using System.Collections.Generic;

namespace Coral.Managed;

public class UniqueIdList<T> where T : notnull
{
	private readonly object m_Lock = new();
	private readonly Dictionary<int, T> m_IdToObject = new();
	private readonly Dictionary<T, int> m_ObjectToId = new();
	private int m_NextId = 1;

	public bool Contains(int id)
	{
		lock (m_Lock)
		{
			return m_IdToObject.ContainsKey(id);
		}
	}

	public int Add(T? obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException(nameof(obj));
		}

		lock (m_Lock)
		{
			if (m_ObjectToId.TryGetValue(obj, out int existingId))
			{
				return existingId;
			}

			int id = m_NextId++;
			m_IdToObject.Add(id, obj);
			m_ObjectToId.Add(obj, id);
			return id;
		}
	}

	public bool TryGetValue(int id, out T? obj)
	{
		lock (m_Lock)
		{
			return m_IdToObject.TryGetValue(id, out obj);
		}
	}

	public void Clear()
	{
		lock (m_Lock)
		{
			m_IdToObject.Clear();
			m_ObjectToId.Clear();
			m_NextId = 1;
		}
	}
}
