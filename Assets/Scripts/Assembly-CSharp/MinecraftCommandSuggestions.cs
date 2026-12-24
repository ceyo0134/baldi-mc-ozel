using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public static class MinecraftCommandSuggestions
{
	private static readonly string[] Targets = new string[6] { "@s", "@p", "@a", "@e", "@n", "@r" };

	public static MinecraftCommandSuggestionList Get(string input, int cursor, bool operatorSource = false)
	{
		cursor = Math.Max(0, Math.Min(input.Length, cursor));
		MinecraftCommandSuggestionList minecraftCommandSuggestionList = new MinecraftCommandSuggestionList
		{
			start = cursor,
			end = cursor
		};
		if (!input.StartsWith("/"))
		{
			return minecraftCommandSuggestionList;
		}
		int permission = (operatorSource ? 2 : MinecraftSessionOptions.PlayerPermissionLevel);
		string text = input.Substring(0, cursor);
		List<MinecraftCommandToken> list;
		try
		{
			list = MinecraftCommandReader.Tokenize(text, tolerateIncomplete: true);
		}
		catch (MinecraftCommandException)
		{
			return minecraftCommandSuggestionList;
		}
		bool flag = text.Length > 0 && char.IsWhiteSpace(text[text.Length - 1]) && (list.Count == 0 || list[list.Count - 1].end < cursor);
		int num = (flag ? list.Count : Math.Max(0, list.Count - 1));
		string prefix = ((flag || list.Count == 0) ? "" : list[list.Count - 1].text);
		minecraftCommandSuggestionList.start = ((flag || list.Count == 0) ? cursor : list[list.Count - 1].start);
		minecraftCommandSuggestionList.end = cursor;
		if (num > 0 && list.Count > 0 && !MinecraftCommandDispatcher.CanUseCommand(list[0].text, permission))
		{
			return minecraftCommandSuggestionList;
		}
		if (list.Count > 1 && list[0].text == "execute")
		{
			int num2 = list.FindIndex((MinecraftCommandToken t) => t.text == "run");
			if (num2 > 0 && ((num2 < list.Count - 1) | flag))
			{
				int num3;
				for (num3 = list[num2].end; num3 < cursor && char.IsWhiteSpace(input[num3]); num3++)
				{
				}
				MinecraftCommandSuggestionList minecraftCommandSuggestionList2 = Get("/" + input.Substring(num3, cursor - num3), cursor - num3 + 1, operatorSource);
				minecraftCommandSuggestionList2.start += num3 - 1;
				minecraftCommandSuggestionList2.end += num3 - 1;
				return minecraftCommandSuggestionList2;
			}
		}
		IEnumerable<string> source = new string[0];
		if (num == 0)
		{
			source = MinecraftCommandDispatcher.Usage.Keys.Where((string command) => MinecraftCommandDispatcher.CanUseCommand(command, permission));
			minecraftCommandSuggestionList.start = 1;
		}
		else
		{
			string text2 = list[0].text;
			MinecraftCommandDispatcher.Usage.TryGetValue(text2, out minecraftCommandSuggestionList.usage);
			if (prefix.StartsWith("@") && prefix.Contains("["))
			{
				if (permission < 2)
				{
					return minecraftCommandSuggestionList;
				}
				return Selector(input, cursor, prefix, minecraftCommandSuggestionList);
			}
			switch (text2)
			{
			case "gamemode":
				source = ((num != 1) ? Targets : new string[4] { "survival", "creative", "adventure", "spectator" });
				break;
			case "execute":
				source = ExecuteChoices(list, num);
				break;
			case "summon":
			{
				IEnumerable<string> enumerable2;
				if (num != 1)
				{
					IEnumerable<string> targets = ((num > 4) ? new string[1] { "{}" } : new string[2] { "~", "^" });
					enumerable2 = targets;
				}
				else
				{
					enumerable2 = MinecraftEntityWorld.SummonableIds;
				}
				source = enumerable2;
				break;
			}
			case "ride":
				source = ((num != 2) ? Targets : new string[2] { "mount", "dismount" });
				break;
			case "fill":
				return FillSuggestions(list, num, prefix, minecraftCommandSuggestionList);
			case "give":
			{
				IEnumerable<string> enumerable;
				switch (num)
				{
				default:
				{
					IEnumerable<string> targets = new string[1] { "1" };
					enumerable = targets;
					break;
				}
				case 2:
					enumerable = MinecraftItemRegistry.All.Select((MinecraftItemDefinition x) => x.id);
					break;
				case 1:
				{
					IEnumerable<string> targets = Targets;
					enumerable = targets;
					break;
				}
				}
				source = enumerable;
				break;
			}
			case "clear":
			{
				IEnumerable<string> enumerable6;
				switch (num)
				{
				default:
				{
					IEnumerable<string> targets = new string[2] { "0", "1" };
					enumerable6 = targets;
					break;
				}
				case 2:
					enumerable6 = MinecraftItemRegistry.All.Select((MinecraftItemDefinition x) => x.id);
					break;
				case 1:
				{
					IEnumerable<string> targets = Targets;
					enumerable6 = targets;
					break;
				}
				}
				source = enumerable6;
				break;
			}
			case "effect":
			{
				object obj;
				if (num != 1)
				{
					if (num != 2)
					{
						obj = ((num == 3) ? MinecraftPlayerEffects.EffectIds : (num switch
						{
							5 => new string[1] { "0" }, 
							4 => new string[2] { "30", "infinite" }, 
							_ => new string[2] { "true", "false" }, 
						}));
					}
					else
					{
						IEnumerable<string> targets = Targets;
						obj = targets;
					}
				}
				else
				{
					IEnumerable<string> targets = new string[2] { "give", "clear" };
					obj = targets;
				}
				source = (IEnumerable<string>)obj;
				break;
			}
			case "enchant":
			{
				IEnumerable<string> enumerable3;
				switch (num)
				{
				default:
				{
					IEnumerable<string> targets = new string[1] { "1" };
					enumerable3 = targets;
					break;
				}
				case 2:
					enumerable3 = MinecraftCommandRegistry.Enchantments.Select((MinecraftCommandRegistry.Enchantment x) => x.id);
					break;
				case 1:
				{
					IEnumerable<string> targets = Targets;
					enumerable3 = targets;
					break;
				}
				}
				source = enumerable3;
				break;
			}
			case "attribute":
				switch (num)
				{
				case 1:
					source = Targets;
					break;
				case 2:
					source = MinecraftCommandAttributes.Ids.Select((string x) => "minecraft:" + x);
					break;
				case 3:
					source = new string[3] { "get", "base", "modifier" };
					break;
				case 4:
					source = ((!(list[3].text == "base")) ? new string[3] { "add", "remove", "value" } : new string[3] { "get", "set", "reset" });
					break;
				case 7:
					source = new string[3] { "add_value", "add_multiplied_base", "add_multiplied_total" };
					break;
				}
				break;
			case "damage":
			{
				IEnumerable<string> enumerable7;
				if (num != 1)
				{
					if (num != 2)
					{
						if (num != 3)
						{
							IEnumerable<string> targets = ((num != 4) ? Targets : new string[2] { "at", "by" });
							enumerable7 = targets;
						}
						else
						{
							enumerable7 = MinecraftCommandRegistry.DamageTypes;
						}
					}
					else
					{
						IEnumerable<string> targets = new string[1] { "1" };
						enumerable7 = targets;
					}
				}
				else
				{
					IEnumerable<string> targets = Targets;
					enumerable7 = targets;
				}
				source = enumerable7;
				break;
			}
			case "kill":
				source = Targets;
				break;
			case "tp":
			case "teleport":
				source = ((num == 1) ? Targets.Concat(new string[2] { "~", "^" }) : new string[3] { "~", "^", "facing" }.Concat(Targets));
				break;
			case "experience":
			case "xp":
				source = ((num != 1) ? ((num == 2) ? Targets : ((num == 3 && list[1].text != "query") ? new string[1] { "1" } : new string[2] { "points", "levels" })) : new string[3] { "add", "set", "query" });
				break;
			case "difficulty":
				source = new string[4] { "peaceful", "easy", "normal", "hard" };
				break;
			case "gamerule":
			{
				IEnumerable<string> enumerable5;
				if (num != 1)
				{
					IEnumerable<string> targets = ((!MinecraftCommandRules.IsInteger(list[1].text)) ? new string[2] { "true", "false" } : new string[1] { MinecraftCommandRules.GetInt(list[1].text).ToString(CultureInfo.InvariantCulture) });
					enumerable5 = targets;
				}
				else
				{
					enumerable5 = MinecraftCommandRules.Keys;
				}
				source = enumerable5;
				break;
			}
			case "tag":
				source = num switch
				{
					2 => new string[3] { "add", "remove", "list" }, 
					1 => Targets, 
					_ => new string[0], 
				};
				break;
			case "item":
				switch (num)
				{
				case 1:
					source = new string[3] { "replace", "fill", "override" };
					break;
				case 2:
					source = new string[1] { "entity" };
					break;
				case 3:
					source = Targets;
					break;
				case 4:
					source = new string[8] { "weapon.mainhand", "weapon.offhand", "armor.head", "armor.chest", "armor.legs", "armor.feet", "hotbar.*", "inventory.*" }.Concat(from i in Enumerable.Range(0, 9)
						select "hotbar." + i).Concat(from i in Enumerable.Range(0, 27)
						select "inventory." + i);
					break;
				case 5:
					source = new string[2] { "with", "from" };
					break;
				case 6:
				{
					IEnumerable<string> enumerable4;
					if (!(list[5].text == "with"))
					{
						IEnumerable<string> targets = new string[1] { "entity" };
						enumerable4 = targets;
					}
					else
					{
						enumerable4 = MinecraftItemRegistry.All.Select((MinecraftItemDefinition x) => x.id);
					}
					source = enumerable4;
					break;
				}
				}
				break;
			case "help":
				source = MinecraftCommandDispatcher.Usage.Keys.Where((string commandName) => MinecraftCommandDispatcher.CanUseCommand(commandName, permission));
				break;
			case "tell":
			case "w":
			case "msg":
			case "tellraw":
				if (num == 1)
				{
					source = ((permission >= 2) ? Targets : new string[1] { (MinecraftChatSystem.Instance != null) ? MinecraftChatSystem.Instance.playerName : "Player" });
				}
				break;
			}
			if (((text2 == "give" && num == 2) || (text2 == "item" && num == 6)) && prefix.Contains("["))
			{
				int val = prefix.LastIndexOf('[');
				int val2 = prefix.LastIndexOf(',');
				int num4 = Math.Max(val, val2) + 1;
				string text3 = prefix.Substring(num4);
				if (text3.IndexOf('=') < 0)
				{
					minecraftCommandSuggestionList.start += num4;
					prefix = text3;
					source = new string[22]
					{
						"minecraft:damage=", "minecraft:max_damage=", "minecraft:repair_cost=", "minecraft:max_stack_size=", "minecraft:enchantments=", "minecraft:stored_enchantments=", "minecraft:dyed_color=", "minecraft:suspicious_stew_effects=", "minecraft:unbreakable=", "minecraft:custom_name=",
						"minecraft:potion_contents=", "minecraft:potion_duration_scale=", "minecraft:fireworks=", "minecraft:banner_patterns=", "minecraft:base_color=", "minecraft:debug_stick_state=", "minecraft:instrument=", "minecraft:painting/variant=", "minecraft:bucket_entity_data=", "minecraft:sulfur_cube_content=",
						"minecraft:axolotl/variant=", "minecraft:salmon/size="
					};
				}
				else
				{
					int num5 = text3.IndexOf('=');
					string text4 = text3.Substring(0, num5).Trim();
					if (text4 == "instrument" || text4 == "minecraft:instrument")
					{
						int num6;
						for (num6 = num4 + num5 + 1; num6 < prefix.Length && char.IsWhiteSpace(prefix[num6]); num6++)
						{
						}
						minecraftCommandSuggestionList.start += num6;
						prefix = prefix.Substring(num6);
						char c = ((prefix.Length > 0 && (prefix[0] == '"' || prefix[0] == '\'')) ? prefix[0] : '\0');
						string instrumentPrefix = ((c != 0) ? prefix.Substring(1).TrimEnd(c) : prefix);
						if (c != 0 && minecraftCommandSuggestionList.end < input.Length && input[minecraftCommandSuggestionList.end] == c)
						{
							minecraftCommandSuggestionList.end++;
						}
						source = from id in MinecraftInstruments.Ids
							where Match(instrumentPrefix, id)
							select "\"" + id + "\"";
						prefix = "";
					}
				}
			}
		}
		foreach (string item in source.Where((string s) => Match(prefix, s)).Distinct().OrderBy((string s) => s, StringComparer.Ordinal)
			.Take(100))
		{
			minecraftCommandSuggestionList.values.Add(item);
		}
		return minecraftCommandSuggestionList;
	}

	private static MinecraftCommandSuggestionList FillSuggestions(List<MinecraftCommandToken> tokens, int arg, string prefix, MinecraftCommandSuggestionList result)
	{
		IEnumerable<string> enumerable = Array.Empty<string>();
		bool flag = arg == 7;
		bool flag2 = arg == 9 && tokens.Count > 8 && tokens[8].text == "replace";
		if (arg >= 1 && arg <= 6)
		{
			enumerable = new string[2] { "~", "^" };
		}
		else if (arg == 8)
		{
			enumerable = new string[6] { "replace", "destroy", "keep", "hollow", "outline", "strict" };
		}
		else if (arg == 10 && tokens.Count > 8 && tokens[8].text == "replace")
		{
			enumerable = new string[4] { "destroy", "hollow", "outline", "strict" };
		}
		else if (flag | flag2)
		{
			int num = prefix.IndexOf('[');
			if (num < 0)
			{
				enumerable = MinecraftBlockCatalog.All.Select((MinecraftBlockDefinition b) => b.id);
				if (flag2)
				{
					enumerable = enumerable.Concat(MinecraftBlockCatalog.TagIds.Select((string text5) => "#" + text5));
				}
				string text = (prefix.StartsWith("#") ? prefix.Substring(1) : prefix);
				if (text.Length > 0)
				{
					try
					{
						string text2 = MinecraftCommandReader.NormalizeId(text);
						if (prefix.StartsWith("#") ? MinecraftBlockCatalog.TagIds.Contains(text2) : ((byte)MinecraftDebugStick.Properties(text2).Length != 0))
						{
							enumerable = enumerable.Concat(new string[1] { prefix + "[" });
						}
					}
					catch (MinecraftCommandException)
					{
					}
				}
			}
			else if (!prefix.Contains("]"))
			{
				string text3 = prefix.Substring(0, num);
				bool flag3 = text3.StartsWith("#");
				string id;
				try
				{
					id = MinecraftCommandReader.NormalizeId(flag3 ? text3.Substring(1) : text3);
				}
				catch (MinecraftCommandException)
				{
					return result;
				}
				MinecraftDebugStick.Property[] source = (flag3 ? MinecraftBlockCatalog.All.Where((MinecraftBlockDefinition b) => MinecraftBlockCatalog.HasTag(b.id, id)).SelectMany((MinecraftBlockDefinition b) => MinecraftDebugStick.Properties(b.id)).ToArray() : MinecraftDebugStick.Properties(id));
				int num2;
				for (num2 = Math.Max(num, prefix.LastIndexOf(',')) + 1; num2 < prefix.Length && char.IsWhiteSpace(prefix[num2]); num2++)
				{
				}
				string text4 = prefix.Substring(num2);
				int num3 = text4.IndexOf('=');
				string input = prefix.Substring(num + 1, num2 - num - 1);
				HashSet<string> used = new HashSet<string>(from p in MinecraftCommandReader.SplitTopLevel(input, ',')
					where p.Contains("=")
					select MinecraftCommandReader.Unquote(p.Substring(0, p.IndexOf('=')).Trim()));
				if (num3 < 0)
				{
					result.start += num2;
					prefix = text4;
					enumerable = from p in source
						where !used.Contains(p.name)
						select p.name + "=";
					if (text4.Length == 0)
					{
						enumerable = enumerable.Concat(new string[1] { "]" });
					}
				}
				else
				{
					string name = MinecraftCommandReader.Unquote(text4.Substring(0, num3).Trim());
					int num4;
					for (num4 = num2 + num3 + 1; num4 < prefix.Length && char.IsWhiteSpace(prefix[num4]); num4++)
					{
					}
					result.start += num4;
					prefix = prefix.Substring(num4);
					if ((enumerable = source.Where((MinecraftDebugStick.Property p) => p.name == name).SelectMany((MinecraftDebugStick.Property p) => p.values).Distinct()
						.ToArray()).Contains(prefix))
					{
						enumerable = enumerable.Concat(new string[1] { prefix + "]" }).Concat((!source.Any((MinecraftDebugStick.Property p) => p.name != name && !used.Contains(p.name))) ? Array.Empty<string>() : new string[1] { prefix + "," });
					}
				}
			}
		}
		result.values.AddRange(enumerable.Where((string s) => Match(prefix, s) || (prefix.StartsWith("#") && !prefix.Contains(":") && s.StartsWith("#minecraft:") && s.Substring(11).StartsWith(prefix.Substring(1), StringComparison.OrdinalIgnoreCase))).Distinct().OrderBy((string s) => s, StringComparer.Ordinal)
			.Take(100));
		return result;
	}

	private static IEnumerable<string> ExecuteChoices(List<MinecraftCommandToken> tokens, int argument)
	{
		string[] result = new string[10] { "as", "at", "positioned", "rotated", "facing", "anchored", "align", "if", "unless", "run" };
		int num = 1;
		while (num < argument)
		{
			string text = tokens[num++].text;
			int num2 = argument - num;
			switch (text)
			{
			case "as":
			case "at":
				if (num2 == 0)
				{
					return Targets;
				}
				num++;
				break;
			case "positioned":
			case "rotated":
			{
				if (num2 == 0)
				{
					if (text == "positioned")
					{
						return new string[3] { "as", "~", "^" };
					}
					return new string[3] { "as", "~", "0" };
				}
				if (tokens[num].text == "as")
				{
					if (num2 == 1)
					{
						return Targets;
					}
					num += 2;
					break;
				}
				int num3 = ((text == "positioned") ? 3 : 2);
				if (num2 < num3)
				{
					if (text == "positioned")
					{
						return new string[2] { "~", "^" };
					}
					return new string[2] { "~", "0" };
				}
				num += num3;
				break;
			}
			case "facing":
				if (num2 == 0)
				{
					return new string[3] { "entity", "~", "^" };
				}
				if (tokens[num].text == "entity")
				{
					switch (num2)
					{
					case 1:
						return Targets;
					case 2:
						return new string[2] { "eyes", "feet" };
					default:
						num += 3;
						break;
					}
				}
				else
				{
					if (num2 < 3)
					{
						return new string[2] { "~", "^" };
					}
					num += 3;
				}
				break;
			case "anchored":
				if (num2 == 0)
				{
					return new string[2] { "eyes", "feet" };
				}
				num++;
				break;
			case "align":
				if (num2 == 0)
				{
					return new string[7] { "x", "y", "z", "xy", "xz", "yz", "xyz" };
				}
				num++;
				break;
			case "if":
			case "unless":
				switch (num2)
				{
				case 0:
					return new string[1] { "entity" };
				case 1:
					return Targets;
				default:
					num += 2;
					break;
				}
				break;
			default:
				return new string[0];
			}
		}
		return result;
	}

	private static bool Match(string prefix, string value)
	{
		if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (prefix.Contains(":"))
		{
			return false;
		}
		int num = value.IndexOf(':');
		if (num >= 0 && (value.StartsWith("minecraft:", StringComparison.Ordinal) || value.StartsWith("school:", StringComparison.Ordinal)))
		{
			return value.Substring(num + 1).StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static MinecraftCommandSuggestionList Selector(string input, int cursor, string token, MinecraftCommandSuggestionList result)
	{
		int val = token.IndexOf('[');
		int val2 = token.LastIndexOf(',');
		int num = Math.Max(val, val2) + 1;
		string text = token.Substring(num);
		int num2 = text.IndexOf('=');
		result.start += num;
		string prefix = text;
		IEnumerable<string> source;
		if (num2 < 0)
		{
			source = new string[16]
			{
				"type=", "name=", "distance=", "limit=", "sort=", "tag=", "gamemode=", "level=", "x=", "y=",
				"z=", "dx=", "dy=", "dz=", "x_rotation=", "y_rotation="
			};
		}
		else
		{
			string text2 = text.Substring(0, num2);
			prefix = text.Substring(num2 + 1);
			result.start += num2 + 1;
			IEnumerable<string> enumerable;
			switch (text2)
			{
			default:
			{
				IEnumerable<string> enumerable2 = new string[0];
				enumerable = enumerable2;
				break;
			}
			case "name":
				enumerable = from n in MinecraftNpcHealth.All
					where n != null
					select (!n.DisplayName.Contains(" ")) ? n.DisplayName : ("\"" + n.DisplayName + "\"");
				break;
			case "gamemode":
			{
				IEnumerable<string> enumerable2 = new string[4] { "survival", "creative", "adventure", "spectator" };
				enumerable = enumerable2;
				break;
			}
			case "sort":
			{
				IEnumerable<string> enumerable2 = new string[4] { "nearest", "furthest", "random", "arbitrary" };
				enumerable = enumerable2;
				break;
			}
			case "type":
				enumerable = new string[3] { "minecraft:player", "minecraft:villager", "minecraft:iron_golem" }.Concat(MinecraftEntityWorld.SummonableIds).Concat(from n in MinecraftNpcHealth.All
					where n != null
					select n.TypeId);
				break;
			}
			source = enumerable;
		}
		result.values.AddRange(source.Where((string s) => Match(prefix, s)).Distinct().OrderBy((string s) => s, StringComparer.Ordinal));
		return result;
	}
}
