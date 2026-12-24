using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

public static class MinecraftCommandLanguage
{
	[Serializable]
	private class Entry
	{
		public string key;

		public string value;
	}

	[Serializable]
	private class File
	{
		public Entry[] entries;
	}

	private static Dictionary<string, string> values;

	public static string Text(string key, params object[] args)
	{
		if (values == null)
		{
			values = new Dictionary<string, string>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftCommands/language");
			if (textAsset != null)
			{
				File file = JsonUtility.FromJson<File>(textAsset.text);
				if (file.entries != null)
				{
					Entry[] entries = file.entries;
					foreach (Entry entry in entries)
					{
						values[entry.key] = entry.value;
					}
				}
			}
		}
		if (!values.TryGetValue(key, out var value))
		{
			value = key;
		}
		int next = 0;
		return Regex.Replace(value, "%(?:(\\d+)\\$)?[sd]", delegate(Match m)
		{
			int num = (m.Groups[1].Success ? (int.Parse(m.Groups[1].Value) - 1) : next++);
			return (num >= args.Length) ? m.Value : Convert.ToString(args[num], CultureInfo.InvariantCulture);
		});
	}
}
