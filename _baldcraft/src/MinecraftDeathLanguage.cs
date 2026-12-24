using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftDeathLanguage
{
	[Serializable]
	private sealed class Entry
	{
		public string key;

		public string value;
	}

	[Serializable]
	private sealed class Data
	{
		public Entry[] entries;
	}

	private static Dictionary<string, string> values;

	public static string Text(string key, params string[] args)
	{
		if (values == null)
		{
			values = new Dictionary<string, string>(StringComparer.Ordinal);
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftUI/death_language");
			if (textAsset != null)
			{
				Entry[] entries = JsonUtility.FromJson<Data>(textAsset.text).entries;
				foreach (Entry entry in entries)
				{
					values[entry.key] = entry.value;
				}
			}
		}
		if (!values.TryGetValue(key, out var value))
		{
			value = key;
		}
		for (int j = 0; j < args.Length; j++)
		{
			value = value.Replace("%" + (j + 1) + "$s", args[j] ?? "");
		}
		int num = 0;
		while (value.Contains("%s") && num < args.Length)
		{
			int num2 = value.IndexOf("%s", StringComparison.Ordinal);
			value = value.Substring(0, num2) + args[num++] + value.Substring(num2 + 2);
		}
		return value;
	}
}
