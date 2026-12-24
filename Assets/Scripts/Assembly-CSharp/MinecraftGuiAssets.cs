using System.Collections.Generic;
using UnityEngine;

public static class MinecraftGuiAssets
{
	private static readonly Dictionary<string, Object> ready = new Dictionary<string, Object>();

	private static readonly Dictionary<string, ResourceRequest> pending = new Dictionary<string, ResourceRequest>();

	private static readonly List<string> completed = new List<string>();

	private static int frame = -1;

	private static int started;

	public static int PendingCount => pending.Count;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetSession()
	{
		ready.Clear();
		pending.Clear();
		completed.Clear();
		frame = -1;
		started = 0;
	}

	private static void Poll()
	{
		if (frame == Time.frameCount)
		{
			return;
		}
		frame = Time.frameCount;
		started = 0;
		completed.Clear();
		foreach (KeyValuePair<string, ResourceRequest> item in pending)
		{
			if (item.Value.isDone)
			{
				ready[item.Key] = item.Value.asset;
				completed.Add(item.Key);
			}
		}
		foreach (string item2 in completed)
		{
			pending.Remove(item2);
		}
	}

	public static bool Prepare<T>(string path) where T : Object
	{
		Poll();
		if (ready.TryGetValue(path, out var value))
		{
			if ((object)value == null || value != null)
			{
				return true;
			}
			ready.Remove(path);
		}
		if (pending.TryGetValue(path, out var value2))
		{
			if (!value2.isDone)
			{
				return false;
			}
			ready[path] = value2.asset;
			pending.Remove(path);
			return true;
		}
		if (started >= 12 || pending.Count >= 64)
		{
			return false;
		}
		started++;
		pending[path] = Resources.LoadAsync<T>(path);
		return false;
	}

	public static T Load<T>(string path) where T : Object
	{
		if (ready.TryGetValue(path, out var value))
		{
			if ((object)value == null || value != null)
			{
				return value as T;
			}
			ready.Remove(path);
		}
		if (pending.TryGetValue(path, out var value2) && value2.isDone)
		{
			ready[path] = value2.asset;
			pending.Remove(path);
			return value2.asset as T;
		}
		T val = Resources.Load<T>(path);
		ready[path] = val;
		return val;
	}
}
