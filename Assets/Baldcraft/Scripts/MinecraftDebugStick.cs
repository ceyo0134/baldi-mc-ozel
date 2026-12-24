using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MinecraftDebugStick : MonoBehaviour
{
	[Serializable]
	public sealed class Property
	{
		public string name;

		public string[] values;
	}

	[Serializable]
	private sealed class Block
	{
		public string id;

		public Property[] properties;
	}

	[Serializable]
	private sealed class Catalog
	{
		public Block[] blocks;
	}

	private static readonly Dictionary<string, Property[]> properties = new Dictionary<string, Property[]>();

	private static bool loaded;

	private string message;

	private float remaining;

	public string LastMessage => message;

	public static Property[] Properties(string id)
	{
		if (!loaded)
		{
			loaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/debug-stick-properties");
			if (textAsset != null)
			{
				Block[] blocks = JsonUtility.FromJson<Catalog>(textAsset.text).blocks;
				foreach (Block block in blocks)
				{
					properties[block.id] = block.properties;
				}
			}
		}
		if (!properties.TryGetValue(MinecraftItemRegistry.NormalizeId(id), out var value))
		{
			return new Property[0];
		}
		return value;
	}

	public static void ValidateComponent(string raw)
	{
		foreach (KeyValuePair<string, string> pair in ReadState(raw))
		{
			if (MinecraftBlockCatalog.Get(pair.Key) == null)
			{
				throw new MinecraftCommandException("Unknown block '" + pair.Key + "'");
			}
			if (!Properties(pair.Key).Any((Property p) => p.name == pair.Value))
			{
				throw new MinecraftCommandException("No property on " + pair.Key + " with name: " + pair.Value);
			}
		}
	}

	private static Dictionary<string, string> ReadState(string raw)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> item in MinecraftCommandDispatcher.ComponentMap(raw))
		{
			dictionary[MinecraftItemRegistry.NormalizeId(item.Key)] = MinecraftCommandDispatcher.SnbtString(item.Value);
		}
		return dictionary;
	}

	private static string Encode(Dictionary<string, string> values)
	{
		return "{" + string.Join(",", from p in values.OrderBy((KeyValuePair<string, string> p) => p.Key, StringComparer.Ordinal)
			select "\"" + p.Key + "\":\"" + p.Value + "\"") + "}";
	}

	public static int RelativeIndex(int count, int current, bool backward)
	{
		if (current >= 0)
		{
			return (current + ((!backward) ? 1 : (count - 1))) % count;
		}
		if (!backward)
		{
			return 0;
		}
		return count - 1;
	}

	private void Message(string value)
	{
		message = value;
		remaining = 3f;
	}

	public bool Interact(MinecraftBlockWorld.Target target, MinecraftItemStack stack, bool cycle, bool backward)
	{
		MinecraftIntegrationManager component = GetComponent<MinecraftIntegrationManager>();
		if (target == null || target.missing || stack == null || stack.IsEmpty || stack.id != "minecraft:debug_stick" || !component.isMinecraftMode || !MinecraftSessionOptions.CanUseGameMasterBlocks(component) || component.isSpectator)
		{
			return false;
		}
		string text = ((target.placed != null) ? target.placed.blockId : target.itemId);
		Property[] array = Properties(text);
		if (array.Length == 0)
		{
			Message(text + " has no properties");
			return false;
		}
		string value;
		Dictionary<string, string> dictionary = (stack.components.TryGetValue("minecraft:debug_stick_state", out value) ? ReadState(value) : new Dictionary<string, string>());
		dictionary.TryGetValue(text, out var name);
		int num = Array.FindIndex(array, (Property p) => p.name == name);
		Dictionary<string, string> state = target.placed.state;
		if (cycle)
		{
			Property property = array[(num >= 0) ? num : 0];
			string value2;
			string value3 = (state.TryGetValue(property.name, out value2) ? value2 : property.values[0]);
			string text2 = property.values[RelativeIndex(property.values.Length, Array.IndexOf(property.values, value3), backward)];
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(state);
			dictionary2[property.name] = text2;
			GetComponent<MinecraftBlockWorld>().UpdatePlacedState(target.placed, dictionary2, notifyNeighbors: false);
			Message("\"" + property.name + "\" to " + text2);
		}
		else
		{
			Property property2 = array[RelativeIndex(array.Length, num, backward)];
			dictionary[text] = property2.name;
			stack.components["minecraft:debug_stick_state"] = Encode(dictionary);
			Message("selected \"" + property2.name + "\" (" + (state.TryGetValue(property2.name, out var value4) ? value4 : property2.values[0]) + ")");
		}
		return true;
	}

	private void Update()
	{
		MinecraftIntegrationManager component = GetComponent<MinecraftIntegrationManager>();
		if (component != null && component.isMinecraftMode && !component.WorldPaused)
		{
			remaining = Mathf.Max(0f, remaining - Time.deltaTime);
		}
	}

	private void OnGUI()
	{
		MinecraftIntegrationManager component = GetComponent<MinecraftIntegrationManager>();
		if (!(remaining <= 0f) && !(component == null) && component.isMinecraftMode && !component.WorldPaused && !GetComponent<MinecraftPlayerStats>().IsDead)
		{
			int num = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height);
			float num2 = (float)Screen.width / (float)num;
			float num3 = (float)Screen.height / (float)num;
			Matrix4x4 matrix = GUI.matrix;
			GUI.matrix = Matrix4x4.Scale(new Vector3(num, num, 1f));
			MinecraftGuiFont.Draw(message, num2 / 2f - MinecraftGuiFont.Width(message) / 2f, num3 - 72f, 1f, new Color(1f, 1f, 1f, Mathf.Min(1f, remaining)));
			GUI.matrix = matrix;
		}
	}
}
