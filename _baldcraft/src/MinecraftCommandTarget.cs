using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class MinecraftCommandTarget
{
	public MinecraftIntegrationManager player;

	public MinecraftNpcHealth npc;

	public MinecraftCommandEntity entity;

	public bool IsPlayer => player != null;

	public bool IsLiving
	{
		get
		{
			if (!IsPlayer)
			{
				return npc != null;
			}
			return true;
		}
	}

	public Transform Transform
	{
		get
		{
			if (!IsPlayer)
			{
				if (!(npc != null))
				{
					return entity.transform;
				}
				return npc.transform;
			}
			return player.transform;
		}
	}

	public string Name
	{
		get
		{
			if (!IsPlayer)
			{
				if (!(npc != null))
				{
					return entity.DisplayName;
				}
				return npc.DisplayName;
			}
			if (!(MinecraftChatSystem.Instance != null))
			{
				return "Player";
			}
			return MinecraftChatSystem.Instance.playerName;
		}
	}

	public string TypeId
	{
		get
		{
			if (!IsPlayer)
			{
				if (!(npc != null))
				{
					return entity.EntityId;
				}
				return npc.TypeId;
			}
			return "minecraft:player";
		}
	}

	public string EntityId
	{
		get
		{
			if (!IsPlayer)
			{
				if (!(npc != null))
				{
					return entity.EntityId;
				}
				return npc.EntityId;
			}
			return "minecraft:player";
		}
	}

	public Vector3 FeetPosition
	{
		get
		{
			if (!IsPlayer)
			{
				if (!(npc != null))
				{
					return entity.FeetPosition;
				}
				return npc.FeetPosition;
			}
			return Transform.position;
		}
	}

	public MinecraftEntityCommandTags Tags
	{
		get
		{
			MinecraftEntityCommandTags component = Transform.GetComponent<MinecraftEntityCommandTags>();
			if (!(component != null))
			{
				return Transform.gameObject.AddComponent<MinecraftEntityCommandTags>();
			}
			return component;
		}
	}

	public Vector3 Position(float scale)
	{
		return FeetPosition / scale;
	}

	public static List<MinecraftCommandTarget> All(MinecraftIntegrationManager manager)
	{
		List<MinecraftCommandTarget> list = new List<MinecraftCommandTarget>();
		if (manager != null && !manager.GetComponent<MinecraftPlayerStats>().IsDead)
		{
			list.Add(new MinecraftCommandTarget
			{
				player = manager
			});
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (item != null && item.IsAvailable && !item.IsDead)
			{
				list.Add(new MinecraftCommandTarget
				{
					npc = item
				});
			}
		}
		foreach (MinecraftCommandEntity item2 in MinecraftCommandEntity.All)
		{
			if (item2 != null && item2.IsAvailable)
			{
				list.Add(new MinecraftCommandTarget
				{
					entity = item2
				});
			}
		}
		return list;
	}

	public static List<MinecraftCommandTarget> Select(MinecraftIntegrationManager manager, MinecraftCommandToken token, bool playersOnly = false, bool single = false, MinecraftCommandSource source = null, bool allowEmpty = false)
	{
		string text = token.text;
		List<MinecraftCommandTarget> list = All(manager);
		float scale = manager.minecraftController.unitsPerBlock;
		if (!text.StartsWith("@"))
		{
			string name = MinecraftCommandReader.Unquote(text);
			List<MinecraftCommandTarget> list2 = list.Where((MinecraftCommandTarget t) => (!playersOnly || t.IsPlayer) && (t.Name == name || t.EntityId == name || t.Tags.Uuid == name)).ToList();
			if (list2.Count == 0 && !allowEmpty)
			{
				throw new MinecraftCommandException(MinecraftCommandLanguage.Text(playersOnly ? "argument.entity.notfound.player" : "argument.entity.notfound.entity"), token.start);
			}
			return list2;
		}
		if (source != null && source.PermissionLevel < 2)
		{
			throw new MinecraftCommandException("Selector not allowed", token.start);
		}
		if (text.Length < 2)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("argument.entity.selector.missing"), token.start + 1);
		}
		char c = text[1];
		if ("spraen".IndexOf(c) < 0)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("argument.entity.selector.unknown", "@" + c), token.start);
		}
		List<KeyValuePair<string, string>> list3 = new List<KeyValuePair<string, string>>();
		if (text.Length > 2)
		{
			if (text[2] != '[' || text[text.Length - 1] != ']')
			{
				throw new MinecraftCommandException("Expected end of options", token.start + 2);
			}
			foreach (string item in MinecraftCommandReader.SplitTopLevel(text.Substring(3, text.Length - 4), ','))
			{
				if (item.Length != 0)
				{
					int num = item.IndexOf('=');
					if (num < 1)
					{
						throw new MinecraftCommandException("Expected value for option '" + item + "'", token.start + 3);
					}
					list3.Add(new KeyValuePair<string, string>(item.Substring(0, num).Trim(), item.Substring(num + 1).Trim()));
				}
			}
		}
		int result = (("sprn".IndexOf(c) >= 0) ? 1 : int.MaxValue);
		object obj;
		switch (c)
		{
		default:
			obj = "arbitrary";
			break;
		case 'r':
			obj = "random";
			break;
		case 'n':
		case 'p':
			obj = "nearest";
			break;
		}
		string text2 = (string)obj;
		Vector3 origin = (source?.Position ?? manager.transform.position) / scale;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, string> item2 in list3)
		{
			if (new string[12]
			{
				"x", "y", "z", "limit", "sort", "distance", "dx", "dy", "dz", "level",
				"x_rotation", "y_rotation"
			}.Contains(item2.Key) && !hashSet.Add(item2.Key))
			{
				throw new MinecraftCommandException("Option '" + item2.Key + "' isn't applicable here", token.start);
			}
			if (item2.Key == "limit")
			{
				if (!int.TryParse(item2.Value, out result) || result < 1)
				{
					throw new MinecraftCommandException("Limit must be at least 1", token.start);
				}
			}
			else if (item2.Key == "sort")
			{
				text2 = item2.Value;
				if (!new string[4] { "nearest", "furthest", "random", "arbitrary" }.Contains(text2))
				{
					throw new MinecraftCommandException("Invalid or unknown sort type '" + text2 + "'", token.start);
				}
			}
			else if (item2.Key == "x" || item2.Key == "y" || item2.Key == "z")
			{
				double num2 = Number(item2.Value);
				origin[(!(item2.Key == "x")) ? ((item2.Key == "y") ? 1 : 2) : 0] = (float)num2;
			}
		}
		if (single && result > 1)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text("argument.entity.toomany"), token.start);
		}
		bool flag = c == 'p' || c == 'a' || c == 'r';
		bool flag2 = list3.Any((KeyValuePair<string, string> p) => p.Key == "type" && (p.Value == "player" || p.Value == "minecraft:player"));
		if (playersOnly && !flag && c != 's' && !flag2)
		{
			throw new MinecraftCommandException("Only players may be affected by this command, but the provided selector includes entities", token.start);
		}
		IEnumerable<MinecraftCommandTarget> enumerable2;
		if (c != 's')
		{
			if (!flag)
			{
				IEnumerable<MinecraftCommandTarget> enumerable = list;
				enumerable2 = enumerable;
			}
			else
			{
				enumerable2 = list.Where((MinecraftCommandTarget t) => t.IsPlayer);
			}
		}
		else if (source == null)
		{
			enumerable2 = list.Where((MinecraftCommandTarget t) => t.IsPlayer);
		}
		else
		{
			IEnumerable<MinecraftCommandTarget> enumerable = ((source.Executor == null) ? new MinecraftCommandTarget[0] : new MinecraftCommandTarget[1] { source.Executor });
			enumerable2 = enumerable;
		}
		IEnumerable<MinecraftCommandTarget> source2 = enumerable2;
		foreach (KeyValuePair<string, string> item3 in list3)
		{
			string key = item3.Key;
			string value = item3.Value;
			bool not = value.StartsWith("!");
			string raw = (not ? value.Substring(1) : value);
			switch (key)
			{
			case "name":
				raw = MinecraftCommandReader.Unquote(raw);
				source2 = source2.Where((MinecraftCommandTarget t) => t.Name == raw != not);
				break;
			case "type":
				if (raw.StartsWith("#"))
				{
					string tagId = MinecraftCommandReader.NormalizeId(raw.Substring(1));
					MinecraftCommandRegistry.Tag typeTag = MinecraftCommandRegistry.EntityTags.FirstOrDefault((MinecraftCommandRegistry.Tag t) => t.id == tagId);
					if (typeTag == null)
					{
						throw new MinecraftCommandException("Unknown entity type tag '" + tagId + "'", token.start);
					}
					source2 = source2.Where((MinecraftCommandTarget t) => typeTag.values.Contains(t.TypeId) != not);
				}
				else
				{
					MinecraftCommandReader.NormalizeId(raw);
					raw = MinecraftEntityWorld.ResolveEntityId(raw);
					if (!list.Any((MinecraftCommandTarget t) => t.TypeId == raw || t.EntityId == raw) && !MinecraftCommandRegistry.EntityTypes.Contains(raw) && !MinecraftEntityWorld.SchoolIds.Contains(raw))
					{
						throw new MinecraftCommandException("Invalid or unknown entity type '" + raw + "'", token.start);
					}
					source2 = source2.Where((MinecraftCommandTarget t) => (t.TypeId == raw || t.EntityId == raw) != not);
				}
				break;
			case "tag":
				raw = MinecraftCommandReader.Unquote(raw);
				source2 = source2.Where((MinecraftCommandTarget t) => ((raw.Length == 0) ? (t.Tags.Tags.Count == 0) : t.Tags.Tags.Contains(raw)) != not);
				break;
			case "team":
				raw = MinecraftCommandReader.Unquote(raw);
				source2 = source2.Where((MinecraftCommandTarget t) => t.Tags.Team == raw != not);
				break;
			case "distance":
			{
				Range(raw, out var min, out var max);
				if ((!double.IsNegativeInfinity(min) && min < 0.0) || max < 0.0)
				{
					throw new MinecraftCommandException("Distance cannot be negative", token.start);
				}
				source2 = source2.Where(delegate(MinecraftCommandTarget t)
				{
					double num3 = Vector3.Distance(t.Position(scale), origin);
					return num3 >= min && num3 <= max;
				});
				break;
			}
			case "level":
			{
				Range(raw, out var lo, out var hi);
				if ((!double.IsNegativeInfinity(lo) && lo < 0.0) || hi < 0.0)
				{
					throw new MinecraftCommandException("Level shouldn't be negative", token.start);
				}
				source2 = source2.Where((MinecraftCommandTarget t) => t.IsPlayer && (double)t.player.GetComponent<MinecraftExperience>().Level >= lo && (double)t.player.GetComponent<MinecraftExperience>().Level <= hi);
				break;
			}
			case "gamemode":
				if (!new string[4] { "survival", "creative", "adventure", "spectator" }.Contains(raw))
				{
					throw new MinecraftCommandException("Invalid or unknown game mode '" + raw + "'", token.start);
				}
				source2 = source2.Where((MinecraftCommandTarget t) => t.IsPlayer && Mode(t.player) == raw != not);
				break;
			case "x_rotation":
			case "y_rotation":
			{
				Range(raw, out var low, out var high);
				source2 = source2.Where(delegate(MinecraftCommandTarget t)
				{
					float target = ((key == "x_rotation") ? MinecraftCommandSource.PitchOf(t) : (0f - MinecraftCommandSource.YawOf(t)));
					target = Mathf.DeltaAngle(0f, target);
					if (!(low <= high))
					{
						if (!((double)target >= low))
						{
							return (double)target <= high;
						}
						return true;
					}
					return (double)target >= low && (double)target <= high;
				});
				break;
			}
			case "scores":
			case "advancements":
			case "predicate":
			case "nbt":
				throw new MinecraftCommandException("Selector option '" + key + "' requires a Minecraft world data service that this school does not provide", token.start);
			default:
				throw new MinecraftCommandException("Unknown option '" + key + "'", token.start);
			case "x":
			case "y":
			case "z":
			case "limit":
			case "sort":
			case "dx":
			case "dy":
			case "dz":
				break;
			}
		}
		if (list3.Any((KeyValuePair<string, string> p) => p.Key == "dx" || p.Key == "dy" || p.Key == "dz"))
		{
			Vector3 vector = origin;
			Vector3 vector2 = origin + Vector3.one;
			foreach (KeyValuePair<string, string> item4 in list3)
			{
				if (item4.Key == "dx" || item4.Key == "dy" || item4.Key == "dz")
				{
					int index = ((!(item4.Key == "dx")) ? ((item4.Key == "dy") ? 1 : 2) : 0);
					float b = (float)Number(item4.Value);
					vector[index] += Mathf.Min(0f, b);
					vector2[index] += Mathf.Max(0f, b);
				}
			}
			Bounds bounds = new Bounds((vector + vector2) / 2f, vector2 - vector);
			source2 = source2.Where((MinecraftCommandTarget t) => bounds.Contains(t.Position(scale)));
		}
		if (playersOnly)
		{
			source2 = source2.Where((MinecraftCommandTarget t) => t.IsPlayer);
		}
		switch (text2)
		{
		case "nearest":
			source2 = source2.OrderBy((MinecraftCommandTarget t) => (t.Position(scale) - origin).sqrMagnitude);
			break;
		case "furthest":
			source2 = source2.OrderByDescending((MinecraftCommandTarget t) => (t.Position(scale) - origin).sqrMagnitude);
			break;
		case "random":
			source2 = source2.OrderBy((MinecraftCommandTarget t) => UnityEngine.Random.value);
			break;
		}
		List<MinecraftCommandTarget> list4 = source2.Take(result).ToList();
		if (list4.Count == 0 && !allowEmpty)
		{
			throw new MinecraftCommandException(MinecraftCommandLanguage.Text(playersOnly ? "argument.entity.notfound.player" : "argument.entity.notfound.entity"), token.start);
		}
		return list4;
	}

	public static string Mode(MinecraftIntegrationManager manager)
	{
		if (!manager.isSpectator)
		{
			if (!manager.isCreative)
			{
				if (!manager.isAdventure)
				{
					return "survival";
				}
				return "adventure";
			}
			return "creative";
		}
		return "spectator";
	}

	private static double Number(string s)
	{
		if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || double.IsInfinity(result) || double.IsNaN(result))
		{
			throw new MinecraftCommandException("Invalid double '" + s + "'");
		}
		return result;
	}

	private static void Range(string value, out double min, out double max)
	{
		int num = value.IndexOf("..", StringComparison.Ordinal);
		if (num < 0)
		{
			min = (max = Number(value));
			return;
		}
		min = ((num == 0) ? double.NegativeInfinity : Number(value.Substring(0, num)));
		max = ((num + 2 == value.Length) ? double.PositiveInfinity : Number(value.Substring(num + 2)));
		if (!(min > max))
		{
			return;
		}
		throw new MinecraftCommandException("Min cannot be bigger than max");
	}
}
