using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftCommandDispatcher
{
	private sealed class BlockArgument
	{
		public string id;

		public bool tag;

		public readonly Dictionary<string, string> properties = new Dictionary<string, string>(StringComparer.Ordinal);

		public bool Matches(MinecraftCommandBlockSnapshot block)
		{
			if (tag ? (!MinecraftBlockCatalog.HasTag(block.id, id)) : (block.id != id))
			{
				return false;
			}
			foreach (KeyValuePair<string, string> property in properties)
			{
				if (!block.state.TryGetValue(property.Key, out var value) || value != property.Value)
				{
					return false;
				}
			}
			return true;
		}
	}

	private sealed class FillArguments
	{
		public Vector3Int from;

		public Vector3Int to;

		public BlockArgument block;

		public BlockArgument filter;

		public string mode = "replace";

		public bool keep;

		public bool strict;
	}

	private sealed class ExecuteStep
	{
		public string kind;

		public string argument;

		public string coordinates;

		public MinecraftCommandToken target;

		public bool eyes;
	}

	private struct TextStyle
	{
		public string color;

		public bool bold;

		public bool italic;

		public bool underlined;

		public bool strikethrough;

		public bool obfuscated;

		public string Codes => color + (bold ? "§l" : "") + (italic ? "§o" : "") + (underlined ? "§n" : "") + (strikethrough ? "§m" : "") + (obfuscated ? "§k" : "");
	}

	public readonly MinecraftIntegrationManager Manager;

	private MinecraftCommandSource Source;

	private readonly bool fixedSource;

	private readonly bool syntaxOnly;

	private readonly int executionDepth;

	private bool reportResult = true;

	public static readonly Dictionary<string, string> Usage = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		{ "gamemode", "gamemode <survival|creative|adventure|spectator> [target]" },
		{ "give", "give <targets> <item> [count]" },
		{ "clear", "clear [targets] [item] [maxCount]" },
		{ "item", "item replace entity <targets> <slot> with <item> [count]" },
		{ "effect", "effect <give <targets> <effect> [seconds|infinite] [amplifier] [hideParticles]|clear [targets] [effect]>" },
		{ "enchant", "enchant <targets> <enchantment> [level]" },
		{ "attribute", "attribute <target> <attribute> <get [scale]|base <get [scale]|set <value>|reset>|modifier <add <id> <value> <operation>|remove <id>|value get <id> [scale]>>" },
		{ "damage", "damage <target> <amount> [damageType] [at <location>|by <entity> [from <cause>]]" },
		{ "execute", "execute <as|at|positioned|rotated|facing|anchored|align|if|unless> ... run <command>" },
		{ "kill", "kill [targets]" },
		{ "teleport", "teleport [targets] <destination|x y z> [yaw pitch|facing <location>]" },
		{ "summon", "summon <entity> [x y z] [nbt]" },
		{ "ride", "ride <target> <mount <vehicle>|dismount>" },
		{ "fill", "fill <from> <to> <block> [destroy|hollow|keep|outline|strict|replace [filter] [destroy|hollow|outline|strict]]" },
		{ "tp", "tp [targets] <destination|x y z> [yaw pitch|facing <location>]" },
		{ "experience", "experience <add|set> <targets> <amount> [points|levels] / experience query <target> <points|levels>" },
		{ "xp", "xp <add|set> <targets> <amount> [points|levels] / xp query <target> <points|levels>" },
		{ "difficulty", "difficulty [peaceful|easy|normal|hard]" },
		{ "gamerule", "gamerule <rule> [value]" },
		{ "tag", "tag <targets> <add <name>|remove <name>|list>" },
		{ "help", "help [command]" },
		{ "say", "say <message>" },
		{ "me", "me <action>" },
		{ "tell", "tell <targets> <message>" },
		{ "msg", "msg <targets> <message>" },
		{ "w", "w <targets> <message>" },
		{ "tellraw", "tellraw <targets> <message>" }
	};

	private static readonly string[] VillagerProfessions = new string[15]
	{
		"none", "armorer", "butcher", "cartographer", "cleric", "farmer", "fisherman", "fletcher", "leatherworker", "librarian",
		"mason", "nitwit", "shepherd", "toolsmith", "weaponsmith"
	};

	private static readonly string[] VillagerTypes = new string[7] { "desert", "jungle", "plains", "savanna", "snow", "swamp", "taiga" };

	private static readonly string[] TextColors = new string[16]
	{
		"black", "dark_blue", "dark_green", "dark_aqua", "dark_red", "dark_purple", "gold", "gray", "dark_gray", "blue",
		"green", "aqua", "red", "light_purple", "yellow", "white"
	};

	private FillArguments ReadFill(MinecraftCommandReader reader)
	{
		FillArguments fillArguments = new FillArguments
		{
			from = BlockPosition(reader),
			to = BlockPosition(reader),
			block = ReadBlock(reader.Read(), allowTag: false)
		};
		if (reader.Has)
		{
			MinecraftCommandToken token = reader.Read();
			if (token.text == "keep")
			{
				fillArguments.keep = true;
			}
			else if (token.text == "replace")
			{
				if (reader.Has)
				{
					fillArguments.filter = ReadBlock(reader.Read(), allowTag: true);
					if (reader.Has)
					{
						ReadFillMode(reader.Read(), fillArguments);
					}
				}
			}
			else
			{
				ReadFillMode(token, fillArguments);
			}
		}
		reader.End();
		return fillArguments;
	}

	private static void ReadFillMode(MinecraftCommandToken token, FillArguments result)
	{
		if (token.text == "strict")
		{
			result.strict = true;
			return;
		}
		if (token.text == "outline" || token.text == "hollow" || token.text == "destroy")
		{
			result.mode = token.text;
			return;
		}
		throw new MinecraftCommandException("Incorrect argument for command", token.start);
	}

	private MinecraftCommandResult Fill(MinecraftCommandReader reader)
	{
		FillArguments fillArguments = ReadFill(reader);
		Vector3Int vector3Int = Vector3Int.Min(fillArguments.from, fillArguments.to);
		Vector3Int vector3Int2 = Vector3Int.Max(fillArguments.from, fillArguments.to);
		if (vector3Int.y < -64 || vector3Int2.y >= 320 || vector3Int.x < -30000000 || vector3Int2.x >= 30000000 || vector3Int.z < -30000000 || vector3Int2.z >= 30000000)
		{
			throw new MinecraftCommandException(Text("argument.pos.outofworld"));
		}
		long num = (long)(vector3Int2.x - vector3Int.x + 1) * (long)(vector3Int2.y - vector3Int.y + 1) * (vector3Int2.z - vector3Int.z + 1);
		int @int = MinecraftCommandRules.GetInt("max_block_modifications");
		if (num > @int)
		{
			throw new MinecraftCommandException(Text("commands.fill.toobig", @int, num));
		}
		MinecraftBlockWorld component = Manager.GetComponent<MinecraftBlockWorld>();
		if (component == null)
		{
			throw new MinecraftCommandException("The school's block service is unavailable");
		}
		if (!component.CanSetBlockFromCommand(fillArguments.block.id, fillArguments.block.properties, out var reason))
		{
			throw new MinecraftCommandException(reason);
		}
		int num2 = 0;
		component.BeginCommandBatch();
		try
		{
			for (int i = vector3Int.z; i <= vector3Int2.z; i++)
			{
				for (int j = vector3Int.y; j <= vector3Int2.y; j++)
				{
					for (int k = vector3Int.x; k <= vector3Int2.x; k++)
					{
						Vector3Int cell = new Vector3Int(k, j, i);
						MinecraftCommandBlockSnapshot minecraftCommandBlockSnapshot = component.CommandBlockAt(cell);
						if ((fillArguments.keep && !minecraftCommandBlockSnapshot.IsAir) || (fillArguments.filter != null && !fillArguments.filter.Matches(minecraftCommandBlockSnapshot)))
						{
							continue;
						}
						bool flag = k > vector3Int.x && k < vector3Int2.x && j > vector3Int.y && j < vector3Int2.y && i > vector3Int.z && i < vector3Int2.z;
						if (!flag || !(fillArguments.mode == "outline"))
						{
							string text = ((flag && fillArguments.mode == "hollow") ? "minecraft:air" : fillArguments.block.id);
							if (component.SetBlockFromCommand(cell, text, (text == fillArguments.block.id) ? fillArguments.block.properties : null, fillArguments.mode == "destroy", fillArguments.strict))
							{
								num2++;
							}
						}
					}
				}
			}
		}
		finally
		{
			component.EndCommandBatch(!fillArguments.strict);
		}
		if (num2 == 0)
		{
			throw new MinecraftCommandException(Text("commands.fill.failed"));
		}
		return Ok(Text("commands.fill.success", num2), num2);
	}

	private Vector3Int BlockPosition(MinecraftCommandReader reader)
	{
		MinecraftCommandToken[] array = new MinecraftCommandToken[3]
		{
			reader.Read(),
			reader.Read(),
			reader.Read()
		};
		bool flag = array.Any((MinecraftCommandToken t) => t.text.StartsWith("^", StringComparison.Ordinal));
		if (flag && array.Any((MinecraftCommandToken t) => !t.text.StartsWith("^", StringComparison.Ordinal)))
		{
			throw new MinecraftCommandException("Cannot mix world & local coordinates", array[0].start);
		}
		double[] array2 = new double[3];
		Vector3 vector = Source.Position / Manager.minecraftController.unitsPerBlock;
		for (int i = 0; i < 3; i++)
		{
			MinecraftCommandToken minecraftCommandToken = array[i];
			bool flag2 = minecraftCommandToken.text.StartsWith("~", StringComparison.Ordinal);
			if (!flag && !flag2 && (!Regex.IsMatch(minecraftCommandToken.text, "^-?\\d+$") || !int.TryParse(minecraftCommandToken.text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var _)))
			{
				throw new MinecraftCommandException(Text("parsing.int.invalid", minecraftCommandToken.text), minecraftCommandToken.start);
			}
			try
			{
				array2[i] = MinecraftCommandReader.Coordinate(minecraftCommandToken.text, vector[i]);
			}
			catch (MinecraftCommandException ex)
			{
				throw new MinecraftCommandException(ex.Message, minecraftCommandToken.start);
			}
		}
		if (flag)
		{
			vector = Source.AnchoredPosition(Manager.minecraftController.unitsPerBlock) / Manager.minecraftController.unitsPerBlock;
			Vector3 vector2 = Quaternion.Euler(0f, Source.Yaw, 0f) * Quaternion.Euler(Source.Pitch, 0f, 0f) * new Vector3(0f - (float)array2[0], (float)array2[1], (float)array2[2]);
			for (int j = 0; j < 3; j++)
			{
				array2[j] = vector[j] + vector2[j];
			}
		}
		for (int k = 0; k < 3; k++)
		{
			if (double.IsNaN(array2[k]) || double.IsInfinity(array2[k]) || array2[k] < -2147483648.0 || array2[k] >= 2147483647.0)
			{
				throw new MinecraftCommandException(Text("argument.pos.outofworld"), array[k].start);
			}
		}
		return new Vector3Int((int)Math.Floor(array2[0]), (int)Math.Floor(array2[1]), (int)Math.Floor(array2[2]));
	}

	private static BlockArgument ReadBlock(MinecraftCommandToken token, bool allowTag)
	{
		string text = token.text;
		int i = 0;
		BlockArgument blockArgument = new BlockArgument();
		if (text.StartsWith("#", StringComparison.Ordinal))
		{
			if (!allowTag)
			{
				throw new MinecraftCommandException(Text("argument.block.tag.disallowed"), token.start);
			}
			blockArgument.tag = true;
			i++;
		}
		int num = i;
		for (; i < text.Length && text[i] != '[' && text[i] != '{' && !char.IsWhiteSpace(text[i]); i++)
		{
		}
		try
		{
			blockArgument.id = MinecraftCommandReader.NormalizeId(text.Substring(num, i - num));
		}
		catch (MinecraftCommandException ex)
		{
			throw new MinecraftCommandException(ex.Message, token.start + num);
		}
		if (blockArgument.tag)
		{
			if (!MinecraftBlockCatalog.TagIds.Contains(blockArgument.id))
			{
				throw new MinecraftCommandException(Text("arguments.block.tag.unknown", blockArgument.id), token.start + num);
			}
		}
		else if (MinecraftBlockCatalog.Get(blockArgument.id) == null)
		{
			throw new MinecraftCommandException(Text("argument.block.id.invalid", blockArgument.id), token.start + num);
		}
		if (i < text.Length && text[i] == '[')
		{
			i++;
			SkipSpace(text, ref i);
			while (i < text.Length && text[i] != ']')
			{
				int num2 = i;
				string name = ReadPropertyString(text, ref i, token.start);
				SkipSpace(text, ref i);
				MinecraftDebugStick.Property property = (blockArgument.tag ? null : MinecraftDebugStick.Properties(blockArgument.id).FirstOrDefault((MinecraftDebugStick.Property p) => p.name == name));
				if (!blockArgument.tag && property == null)
				{
					throw new MinecraftCommandException(Text("argument.block.property.unknown", blockArgument.id, name), token.start + num2);
				}
				if (blockArgument.properties.ContainsKey(name))
				{
					throw new MinecraftCommandException(Text("argument.block.property.duplicate", name, blockArgument.id), token.start + num2);
				}
				if (i >= text.Length || text[i] != '=')
				{
					throw new MinecraftCommandException(Text("argument.block.property.novalue", name, blockArgument.id), token.start + i);
				}
				i++;
				SkipSpace(text, ref i);
				int num3 = i;
				string text2 = ReadPropertyString(text, ref i, token.start);
				if (!blockArgument.tag && !property.values.Contains(text2))
				{
					throw new MinecraftCommandException(Text("argument.block.property.invalid", blockArgument.id, text2, name), token.start + num3);
				}
				blockArgument.properties.Add(name, text2);
				SkipSpace(text, ref i);
				if (i < text.Length && text[i] == ',')
				{
					i++;
					SkipSpace(text, ref i);
				}
				else if (i >= text.Length || text[i] != ']')
				{
					throw new MinecraftCommandException(Text("argument.block.property.unclosed"), token.start + i);
				}
			}
			if (i >= text.Length)
			{
				throw new MinecraftCommandException(Text("argument.block.property.unclosed"), token.start + i);
			}
			i++;
		}
		if (i < text.Length && text[i] == '{')
		{
			Dictionary<string, string> dictionary;
			try
			{
				dictionary = ComponentMap(text.Substring(i));
			}
			catch (MinecraftCommandException ex2)
			{
				throw new MinecraftCommandException(ex2.Message, token.start + i);
			}
			if (dictionary.Count != 0)
			{
				throw new MinecraftCommandException("Block entity NBT is not implemented by this school's /fill service", token.start + i);
			}
			i = text.Length;
		}
		if (i != text.Length)
		{
			throw new MinecraftCommandException("Expected whitespace to end one argument, but found trailing data", token.start + i);
		}
		return blockArgument;
	}

	private static void SkipSpace(string text, ref int cursor)
	{
		while (cursor < text.Length && char.IsWhiteSpace(text[cursor]))
		{
			cursor++;
		}
	}

	private static string ReadPropertyString(string text, ref int cursor, int offset)
	{
		int num = cursor;
		if (cursor < text.Length && (text[cursor] == '"' || text[cursor] == '\''))
		{
			char c = text[cursor++];
			bool flag = false;
			while (cursor < text.Length)
			{
				char c2 = text[cursor++];
				if (flag)
				{
					flag = false;
				}
				else if (c2 == '\\')
				{
					flag = true;
				}
				else if (c2 == c)
				{
					return MinecraftCommandReader.Unquote(text.Substring(num, cursor - num));
				}
			}
			throw new MinecraftCommandException("Unclosed quoted string", offset + num);
		}
		while (cursor < text.Length && (char.IsLetterOrDigit(text[cursor]) || "_-+.".IndexOf(text[cursor]) >= 0))
		{
			cursor++;
		}
		return text.Substring(num, cursor - num);
	}

	public static bool CanUseCommand(string command, int permissionLevel)
	{
		if (permissionLevel < 2)
		{
			switch (command)
			{
			default:
				return command == "w";
			case "help":
			case "me":
			case "tell":
			case "msg":
				break;
			}
		}
		return true;
	}

	public MinecraftCommandDispatcher(MinecraftIntegrationManager manager)
	{
		Manager = manager;
	}

	public MinecraftCommandDispatcher(MinecraftIntegrationManager manager, MinecraftCommandSource source)
		: this(manager, source, 0)
	{
	}

	private MinecraftCommandDispatcher(MinecraftIntegrationManager manager, MinecraftCommandSource source, int depth, bool validate = false)
	{
		Manager = manager;
		Source = source;
		fixedSource = true;
		executionDepth = depth;
		syntaxOnly = validate;
	}

	public MinecraftCommandResult Execute(string input)
	{
		reportResult = true;
		MinecraftCommandResult minecraftCommandResult = ExecuteCore(input);
		if (!syntaxOnly && reportResult)
		{
			Source?.ResultCallback?.Invoke(minecraftCommandResult);
		}
		return minecraftCommandResult;
	}

	private MinecraftCommandResult ExecuteCore(string input)
	{
		try
		{
			if (Manager == null || !Manager.isMinecraftMode)
			{
				throw new MinecraftCommandException("Commands are available in Minecraft mode.");
			}
			if (!fixedSource)
			{
				Source = MinecraftCommandSource.Player(Manager);
			}
			if (executionDepth > 64)
			{
				throw new MinecraftCommandException("Command execution exceeded the maximum chain depth");
			}
			MinecraftCommandReader minecraftCommandReader = new MinecraftCommandReader(input);
			string text = minecraftCommandReader.Read().text;
			if (!CanUseCommand(text, Source.PermissionLevel))
			{
				throw new MinecraftCommandException("Unknown or incomplete command, see below for error", input.StartsWith("/") ? 1 : 0);
			}
			if (syntaxOnly)
			{
				return ValidateSyntax(text, minecraftCommandReader);
			}
			if (Usage.ContainsKey(text))
			{
				MinecraftCommandResult result = new MinecraftCommandDispatcher(Manager, Source, executionDepth, validate: true).Execute(input);
				if (!result.success)
				{
					return result;
				}
			}
			switch (text)
			{
			case "gamemode":
				return GameMode(minecraftCommandReader);
			case "give":
				return Give(minecraftCommandReader);
			case "clear":
				return Clear(minecraftCommandReader);
			case "item":
				return Item(minecraftCommandReader);
			case "effect":
				return Effect(minecraftCommandReader);
			case "enchant":
				return Enchant(minecraftCommandReader);
			case "attribute":
				return Attribute(minecraftCommandReader);
			case "damage":
				return Damage(minecraftCommandReader);
			case "kill":
				return Kill(minecraftCommandReader);
			case "teleport":
			case "tp":
				return Teleport(minecraftCommandReader);
			case "execute":
				return ExecuteContext(minecraftCommandReader);
			case "summon":
				return Summon(minecraftCommandReader);
			case "ride":
				return Ride(minecraftCommandReader);
			case "fill":
				return Fill(minecraftCommandReader);
			case "experience":
			case "xp":
				return Experience(minecraftCommandReader);
			case "difficulty":
				return Difficulty(minecraftCommandReader);
			case "gamerule":
				return GameRule(minecraftCommandReader);
			case "tag":
				return Tag(minecraftCommandReader);
			case "help":
			{
				string text2 = (minecraftCommandReader.Has ? minecraftCommandReader.String() : "");
				minecraftCommandReader.End();
				if (text2.Length > 0)
				{
					if (!CanUseCommand(text2, Source.PermissionLevel) || !Usage.TryGetValue(text2, out var value))
					{
						throw new MinecraftCommandException("Unknown command");
					}
					return Ok("/" + value);
				}
				return Ok(string.Join("\n", from p in Usage
					where CanUseCommand(p.Key, Source.PermissionLevel) && p.Key != "tp" && p.Key != "xp" && p.Key != "msg" && p.Key != "w"
					select "/" + p.Value));
			}
			case "say":
			case "me":
			case "tell":
			case "msg":
			case "w":
			case "tellraw":
				return Message(text, minecraftCommandReader);
			case "time":
			case "weather":
			case "seed":
			case "setblock":
			case "data":
			case "scoreboard":
			case "advancement":
			case "recipe":
			case "loot":
			case "function":
			case "locate":
			case "spawnpoint":
			case "setworldspawn":
			case "worldborder":
				throw new MinecraftCommandException("/" + text + " requires a Minecraft world service that this school does not provide", 0);
			default:
				throw new MinecraftCommandException("Unknown or incomplete command, see below for error", input.StartsWith("/") ? 1 : 0);
			}
		}
		catch (MinecraftCommandException ex)
		{
			return new MinecraftCommandResult(success: false, ex.Message, 0, ex.Cursor);
		}
		catch (ArgumentException ex2)
		{
			return new MinecraftCommandResult(success: false, ex2.Message, 0);
		}
	}

	private MinecraftCommandResult Ok(string text, int value = 1)
	{
		return new MinecraftCommandResult(success: true, text, value);
	}

	private static string SummonType(MinecraftCommandToken token)
	{
		MinecraftCommandReader.NormalizeId(token.text);
		string text = MinecraftEntityWorld.ResolveEntityId(token.text);
		if (!MinecraftCommandRegistry.EntityTypes.Contains(text) && !MinecraftEntityWorld.SchoolIds.Contains(text))
		{
			throw new MinecraftCommandException("Can't find element '" + text + "' of type 'minecraft:entity_type'", token.start);
		}
		if (!MinecraftEntityWorld.IsSupported(text))
		{
			throw new MinecraftCommandException("Entity type '" + text + "' is not implemented in this school", token.start);
		}
		return text;
	}

	private static Dictionary<string, string> SummonNbt(MinecraftCommandReader reader, string id)
	{
		if (!reader.Has)
		{
			return null;
		}
		MinecraftCommandToken minecraftCommandToken = reader.Read();
		Dictionary<string, string> dictionary;
		try
		{
			dictionary = ComponentMap(minecraftCommandToken.text);
		}
		catch (MinecraftCommandException ex)
		{
			throw new MinecraftCommandException(ex.Message, minecraftCommandToken.start);
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			int value;
			if (item.Key == "Age" && MinecraftEntityWorld.CanBeBaby(id) && !MinecraftEntityWorld.IsZombieFamily(id))
			{
				if (!TrySnbtInt(item.Value, out value))
				{
					throw new MinecraftCommandException("Expected integer Age", minecraftCommandToken.start);
				}
			}
			else if (item.Key == "IsBaby" && MinecraftEntityWorld.IsZombieFamily(id))
			{
				if (item.Value != "true" && item.Value != "false" && !TrySnbtInt(item.Value, out value))
				{
					throw new MinecraftCommandException("Expected boolean IsBaby", minecraftCommandToken.start);
				}
			}
			else if (!ValidateMobData(id, item.Key, item.Value) && !ValidateExtraSummonData(id, item.Key, item.Value))
			{
				throw new MinecraftCommandException("Entity NBT field '" + item.Key + "' is not implemented for '" + id + "' in this school", minecraftCommandToken.start);
			}
		}
		return dictionary;
	}

	private MinecraftCommandResult Summon(MinecraftCommandReader reader)
	{
		string text = SummonType(reader.Read());
		Vector3 vector = (reader.Has ? Position(reader) : Source.Position);
		Dictionary<string, string> dictionary = SummonNbt(reader, text);
		reader.End();
		MinecraftEntityWorld component = Manager.GetComponent<MinecraftEntityWorld>();
		if (component == null)
		{
			throw new MinecraftCommandException("The school's entity service is unavailable");
		}
		ValidateMobOwnerBeforeSpawn(dictionary);
		GameObject gameObject;
		switch (text)
		{
		case "minecraft:painting":
		{
			string value4;
			string variant = ((dictionary != null && dictionary.TryGetValue("variant", out value4)) ? MinecraftCommandReader.Unquote(value4) : "minecraft:kebab");
			int value5;
			int facing2 = ((dictionary != null && dictionary.TryGetValue("facing", out value4) && TrySnbtInt(value4, out value5)) ? value5 : 0);
			string customName = ((dictionary != null && dictionary.TryGetValue("CustomName", out value4)) ? TextComponent(value4) : null);
			gameObject = Manager.GetComponent<MinecraftPaintings>().Summon(vector, variant, facing2, customName);
			break;
		}
		case "minecraft:item_frame":
		case "minecraft:glow_item_frame":
		{
			string value3;
			int facing = ((dictionary != null && dictionary.TryGetValue("Facing", out value3)) ? RequireMobInt("Facing", value3, 0, 5) : 2);
			int rotation = ((dictionary != null && dictionary.TryGetValue("ItemRotation", out value3)) ? RequireMobInt("ItemRotation", value3, 0, 7) : 0);
			MinecraftItemStack item = ((dictionary != null && dictionary.TryGetValue("Item", out value3)) ? MinecraftContainerContents.DecodeItem(value3) : null);
			bool invisible = dictionary != null && dictionary.TryGetValue("Invisible", out value3) && SummonBool(value3);
			bool fixedFrame = dictionary != null && dictionary.TryGetValue("Fixed", out value3) && SummonBool(value3);
			gameObject = Manager.GetComponent<MinecraftItemFrames>().Summon(vector, text == "minecraft:glow_item_frame", facing, item, rotation, invisible, fixedFrame);
			break;
		}
		case "minecraft:cushion":
		{
			string value2;
			string text2 = ((dictionary != null && dictionary.TryGetValue("color", out value2)) ? SnbtString(value2) : "white");
			gameObject = Manager.GetComponent<MinecraftCushions>().Spawn("minecraft:" + text2 + "_cushion", vector).root;
			break;
		}
		case "minecraft:end_crystal":
		{
			string value;
			bool showBottom = dictionary == null || !dictionary.TryGetValue("ShowBottom", out value) || SummonBool(value);
			bool invulnerable = dictionary != null && dictionary.TryGetValue("Invulnerable", out value) && SummonBool(value);
			Vector3Int? beamTarget = ((dictionary != null && dictionary.TryGetValue("beam_target", out value)) ? new Vector3Int?(MobBlockPos(value)) : null);
			gameObject = Manager.GetComponent<MinecraftEndCrystals>().Summon(vector, showBottom, beamTarget, invulnerable);
			break;
		}
		default:
			gameObject = component.Summon(text, vector, dictionary == null);
			break;
		}
		MinecraftNpcHealth health = gameObject.GetComponent<MinecraftNpcHealth>();
		if (dictionary != null && health != null)
		{
			MinecraftEntityWorld.Actor actor = component.Actors.First((MinecraftEntityWorld.Actor a) => a.health == health);
			if (dictionary.TryGetValue("Age", out var value6) && TrySnbtInt(value6, out var value7))
			{
				component.SetAge(actor, value7);
			}
			if (dictionary.TryGetValue("IsBaby", out value6))
			{
				component.SetBaby(actor, value6 == "true" || (TrySnbtInt(value6, out value7) && value7 != 0));
			}
			if (dictionary.TryGetValue("Invul", out value6) && TrySnbtInt(value6, out value7))
			{
				component.SetWitherInvulnerable(health, value7);
			}
			if (dictionary.TryGetValue("DragonPhase", out value6) && TrySnbtInt(value6, out value7))
			{
				component.SetDragonPhase(health, value7);
			}
			if (dictionary.TryGetValue("Size", out value6) && TrySnbtInt(value6, out value7))
			{
				component.SetCubeSize(actor, value7 + 1);
			}
			if (dictionary.TryGetValue("Pumpkin", out value6))
			{
				component.SetSnowGolemPumpkin(actor, value6 == "true" || (TrySnbtInt(value6, out value7) && value7 != 0));
			}
			ConfigurePassiveSummon(component, actor, dictionary);
			ConfigureMobData(component, actor, dictionary);
		}
		ConfigureCommonEntityNbt(gameObject, dictionary);
		ConfigureSummonedProjectile(gameObject, dictionary);
		MinecraftCommandEntity component2 = gameObject.GetComponent<MinecraftCommandEntity>();
		return Ok(Text("commands.summon.success", (health != null) ? health.DisplayName : ((component2 != null) ? component2.DisplayName : "Primed TNT")));
	}

	private List<MinecraftCommandTarget> Select(MinecraftCommandReader r, bool players = false, bool single = false)
	{
		return MinecraftCommandTarget.Select(Manager, r.Read(), players, single, Source);
	}

	private List<MinecraftCommandTarget> Self(bool playerOnly = false)
	{
		if (Source.Executor == null || (playerOnly && !Source.Executor.IsPlayer))
		{
			throw new MinecraftCommandException("Only players may be affected by this command");
		}
		return new List<MinecraftCommandTarget> { Source.Executor };
	}

	private static string Names(List<MinecraftCommandTarget> targets)
	{
		if (targets.Count != 1)
		{
			return targets.Count.ToString(CultureInfo.InvariantCulture);
		}
		return targets[0].Name;
	}

	private static string Text(string id, params object[] args)
	{
		return MinecraftCommandLanguage.Text(id, args);
	}

	private MinecraftCommandResult GameMode(MinecraftCommandReader r)
	{
		MinecraftCommandToken minecraftCommandToken = r.Read();
		string text = minecraftCommandToken.text;
		if (!new string[4] { "survival", "creative", "adventure", "spectator" }.Contains(text))
		{
			throw new MinecraftCommandException("Invalid game mode '" + text + "'", minecraftCommandToken.start);
		}
		List<MinecraftCommandTarget> obj = (r.Has ? Select(r, players: true) : Self(playerOnly: true));
		r.End();
		int num = 0;
		foreach (MinecraftCommandTarget item in obj)
		{
			if (MinecraftCommandTarget.Mode(item.player) != text)
			{
				item.player.SetGameMode(text);
				num++;
			}
		}
		if (num != 0)
		{
			return Ok(Text("commands.gamemode.success.self", Text("gameMode." + text)), num);
		}
		return Ok("", 0);
	}

	private MinecraftCommandResult Give(MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> list = Select(r, players: true);
		MinecraftItemStack minecraftItemStack = ParseItem(r.Read());
		int num = ((!r.Has) ? 1 : r.Int(1));
		r.End();
		if (num > minecraftItemStack.MaxStack * 100)
		{
			throw new MinecraftCommandException(Text("commands.give.failed.toomanyitems", minecraftItemStack.MaxStack * 100, minecraftItemStack.DisplayName));
		}
		foreach (MinecraftCommandTarget item in list)
		{
			MinecraftInventory component = item.player.GetComponent<MinecraftInventory>();
			MinecraftItemStack minecraftItemStack2 = minecraftItemStack.Clone();
			minecraftItemStack2.count = num;
			int num2 = component.Add(minecraftItemStack2);
			if (num2 > 0)
			{
				minecraftItemStack2.count = num2;
				DropRemainder(component, minecraftItemStack2);
			}
		}
		return Ok(Text("commands.give.success." + ((list.Count == 1) ? "single" : "multiple"), num, minecraftItemStack.DisplayName, Names(list)), list.Count);
	}

	private static void DropRemainder(MinecraftInventory inventory, MinecraftItemStack stack)
	{
		inventory.DropStack(stack);
	}

	private MinecraftCommandResult Clear(MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> list = (r.Has ? Select(r, players: true) : Self(playerOnly: true));
		MinecraftItemStack filter = null;
		MinecraftCommandRegistry.Tag tag = null;
		if (r.Has)
		{
			MinecraftCommandToken token = r.Read();
			if (token.text.StartsWith("#"))
			{
				string id = MinecraftCommandReader.NormalizeId(token.text.Substring(1));
				tag = MinecraftCommandRegistry.ItemTags.FirstOrDefault((MinecraftCommandRegistry.Tag t) => t.id == id);
				if (tag == null)
				{
					throw new MinecraftCommandException("Unknown item tag '" + id + "'", token.start);
				}
			}
			else if (token.text != "*")
			{
				filter = ParseItem(token);
			}
		}
		int num = (r.Has ? r.Int(0) : (-1));
		r.End();
		int num2 = 0;
		foreach (MinecraftCommandTarget item in list)
		{
			num2 += item.player.GetComponent<MinecraftInventory>().Clear((MinecraftItemStack s) => (tag == null) ? (filter == null || Matches(s, filter)) : tag.values.Contains(s.id), num);
		}
		if (num2 == 0)
		{
			throw new MinecraftCommandException("No items were found on player " + Names(list));
		}
		return Ok(Text("commands.clear." + ((num == 0) ? "test" : "success") + "." + ((list.Count == 1) ? "single" : "multiple"), num2, Names(list)), num2);
	}

	private static bool Matches(MinecraftItemStack stack, MinecraftItemStack filter)
	{
		if (stack == null || stack.IsEmpty || stack.id != filter.id)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> component in filter.components)
		{
			switch (component.Key)
			{
			case "minecraft:damage":
				if (stack.damage != filter.damage)
				{
					return false;
				}
				break;
			case "minecraft:max_damage":
				if (stack.MaxDamage != filter.MaxDamage)
				{
					return false;
				}
				break;
			case "minecraft:max_stack_size":
				if (stack.MaxStack != filter.MaxStack)
				{
					return false;
				}
				break;
			case "minecraft:unbreakable":
				if (!stack.Unbreakable)
				{
					return false;
				}
				break;
			case "minecraft:custom_name":
				if (!stack.components.ContainsKey(component.Key) || stack.DisplayName != filter.DisplayName)
				{
					return false;
				}
				break;
			case "minecraft:enchantments":
				if (stack.enchantments.Count != filter.enchantments.Count || filter.enchantments.Any((KeyValuePair<string, int> e) => stack.GetEnchantment(e.Key) != e.Value))
				{
					return false;
				}
				break;
			default:
			{
				if (!stack.components.TryGetValue(component.Key, out var value) || value != component.Value)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	private MinecraftCommandResult Item(MinecraftCommandReader r)
	{
		string text = r.String();
		if (text != "replace" && text != "fill" && text != "override")
		{
			throw new MinecraftCommandException("Expected literal replace, fill or override", r.Cursor);
		}
		r.Literal("entity");
		List<MinecraftCommandTarget> list = Select(r, players: true);
		string text2 = r.String();
		List<MinecraftItemStack> list2 = new List<MinecraftItemStack>();
		MinecraftItemStack minecraftItemStack;
		if (r.Peek == "with")
		{
			r.Read();
			minecraftItemStack = ParseItem(r.Read());
			minecraftItemStack.count = ((!r.Has) ? 1 : r.Int(1, 99));
			list2.Add(minecraftItemStack);
		}
		else
		{
			if (!(r.Peek == "from"))
			{
				throw new MinecraftCommandException("Expected literal with or from", r.Cursor);
			}
			r.Read();
			r.Literal("entity");
			MinecraftCommandTarget minecraftCommandTarget = Select(r, players: false, single: true)[0];
			if (!minecraftCommandTarget.IsPlayer)
			{
				throw new MinecraftCommandException("This entity does not have an item inventory");
			}
			MinecraftInventory component = minecraftCommandTarget.player.GetComponent<MinecraftInventory>();
			int[] array = Slots(r.String(), component);
			foreach (int num in array)
			{
				list2.Add(component.slots[num].Clone());
			}
			minecraftItemStack = list2[0];
		}
		r.End();
		int num2 = 0;
		foreach (MinecraftCommandTarget item in list)
		{
			MinecraftInventory component2 = item.player.GetComponent<MinecraftInventory>();
			int[] array2 = Slots(text2, component2);
			int num3 = 0;
			int[] array = array2;
			foreach (int slot in array)
			{
				MinecraftItemStack minecraftItemStack2;
				if (text == "fill")
				{
					minecraftItemStack2 = list2[num3++ % list2.Count];
				}
				else if (num3 < list2.Count)
				{
					minecraftItemStack2 = list2[num3++];
				}
				else
				{
					if (!(text == "override"))
					{
						break;
					}
					minecraftItemStack2 = new MinecraftItemStack();
				}
				if (minecraftItemStack2.count > minecraftItemStack2.MaxStack)
				{
					throw new MinecraftCommandException("Item count exceeds maximum stack size");
				}
				component2.SetSlotFromCommand(slot, minecraftItemStack2.Clone());
				num2++;
			}
		}
		if (num2 == 0)
		{
			throw new MinecraftCommandException("No items were replaced");
		}
		if (list.Count != 1)
		{
			return Ok(Text("commands.item.entity.replace.success.multiple.known_item", list.Count, minecraftItemStack.DisplayName), num2);
		}
		return Ok(Text("commands.item.entity.replace.success.single.known_item", num2, list[0].Name, minecraftItemStack.DisplayName), num2);
	}

	public static int Slot(string slot, MinecraftInventory inventory)
	{
		switch (slot)
		{
		case "weapon.mainhand":
			return inventory.selected;
		case "weapon.offhand":
			return 40;
		case "armor.feet":
			return 36;
		case "armor.legs":
			return 37;
		case "armor.chest":
			return 38;
		case "armor.head":
			return 39;
		default:
		{
			if (slot.StartsWith("hotbar.") && int.TryParse(slot.Substring(7), out var result) && result >= 0 && result < 9)
			{
				return result;
			}
			if (slot.StartsWith("inventory.") && int.TryParse(slot.Substring(10), out result) && result >= 0 && result < 27)
			{
				return result + 9;
			}
			throw new MinecraftCommandException("Unknown slot '" + slot + "'");
		}
		}
	}

	private static int[] Slots(string text, MinecraftInventory inventory)
	{
		return text switch
		{
			"hotbar.*" => Enumerable.Range(0, 9).ToArray(), 
			"inventory.*" => Enumerable.Range(9, 27).ToArray(), 
			"armor.*" => Enumerable.Range(36, 4).ToArray(), 
			"weapon.*" => new int[2] { inventory.selected, 40 }, 
			_ => new int[1] { Slot(text, inventory) }, 
		};
	}

	private MinecraftCommandResult Effect(MinecraftCommandReader r)
	{
		string text = r.String();
		if (text != "give" && text != "clear")
		{
			throw new MinecraftCommandException("Expected literal give or clear", r.Cursor);
		}
		List<MinecraftCommandTarget> list = (r.Has ? Select(r) : Self());
		string text2 = (r.Has ? MinecraftCommandReader.NormalizeId(r.String()) : null);
		if (text == "give" && text2 == null)
		{
			throw new MinecraftCommandException("Unknown or incomplete command, see below for error", r.Cursor);
		}
		if (text2 != null && !MinecraftPlayerEffects.IsValid(text2))
		{
			throw new MinecraftCommandException("Can't find element '" + text2 + "' of type 'minecraft:mob_effect'");
		}
		int num = 30;
		int amplifier = 0;
		bool hideParticles = false;
		if (text == "give")
		{
			bool flag = text2 == "minecraft:instant_health" || text2 == "minecraft:instant_damage" || text2 == "minecraft:saturation";
			num = (flag ? 1 : 30);
			if (r.Has)
			{
				if (r.Peek == "infinite")
				{
					num = -1;
					r.Read();
				}
				else
				{
					num = r.Int(1, 1000000);
				}
			}
			if (r.Has)
			{
				amplifier = r.Int(0, 255);
			}
			if (r.Has)
			{
				hideParticles = r.Bool();
			}
			r.End();
			int durationTicks = ((num == -1) ? (-1) : (flag ? num : (num * 20)));
			int num2 = 0;
			foreach (MinecraftCommandTarget item in list)
			{
				bool num3;
				if (!item.IsPlayer)
				{
					if (!(item.npc != null))
					{
						continue;
					}
					num3 = item.npc.GiveEffect(text2, durationTicks, amplifier, hideParticles);
				}
				else
				{
					num3 = item.player.GetComponent<MinecraftPlayerEffects>().Give(text2, durationTicks, amplifier, hideParticles);
				}
				if (num3)
				{
					num2++;
				}
			}
			if (num2 == 0)
			{
				throw new MinecraftCommandException(Text("commands.effect.give.failed"));
			}
			return Ok(Text("commands.effect.give.success." + ((list.Count == 1) ? "single" : "multiple"), Text("effect." + text2.Replace(':', '.')), Names(list)), num2);
		}
		r.End();
		int num4 = 0;
		foreach (MinecraftCommandTarget item2 in list)
		{
			num4 += (item2.IsPlayer ? item2.player.GetComponent<MinecraftPlayerEffects>().Clear(text2) : ((item2.npc != null) ? item2.npc.ClearEffects(text2) : 0));
		}
		if (num4 == 0)
		{
			throw new MinecraftCommandException(Text((text2 == null) ? "commands.effect.clear.everything.failed" : "commands.effect.clear.specific.failed"));
		}
		if (text2 != null)
		{
			return Ok(Text("commands.effect.clear.specific.success." + ((list.Count == 1) ? "single" : "multiple"), Text("effect." + text2.Replace(':', '.')), Names(list)), num4);
		}
		return Ok(Text("commands.effect.clear.everything.success." + ((list.Count == 1) ? "single" : "multiple"), Names(list)), num4);
	}

	private MinecraftCommandResult Enchant(MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> list = Select(r);
		string id = MinecraftCommandReader.NormalizeId(r.String());
		MinecraftCommandRegistry.Enchantment enchant = MinecraftCommandRegistry.GetEnchantment(id);
		if (enchant == null)
		{
			throw new MinecraftCommandException("Can't find element '" + id + "' of type 'minecraft:enchantment'");
		}
		int num = ((!r.Has) ? 1 : r.Int(0));
		r.End();
		if (num > enchant.maxLevel)
		{
			throw new MinecraftCommandException(Text("commands.enchant.failed.level", num, enchant.maxLevel));
		}
		int num2 = 0;
		foreach (MinecraftCommandTarget item in list)
		{
			if (!item.IsPlayer)
			{
				if (list.Count == 1)
				{
					throw new MinecraftCommandException(Text("commands.enchant.failed.entity", item.Name));
				}
				continue;
			}
			MinecraftItemStack held = item.player.GetComponent<MinecraftInventory>().Held;
			if (held.IsEmpty)
			{
				if (list.Count == 1)
				{
					throw new MinecraftCommandException(Text("commands.enchant.failed.itemless", item.Name));
				}
			}
			else if (!enchant.supported.Contains(held.id) || held.enchantments.Keys.Any((string k) => k != id && enchant.exclusive.Contains(k)))
			{
				if (list.Count == 1)
				{
					throw new MinecraftCommandException(Text("commands.enchant.failed.incompatible", held.DisplayName));
				}
			}
			else
			{
				held.enchantments[id] = num;
				num2++;
			}
		}
		if (num2 == 0)
		{
			throw new MinecraftCommandException(Text("commands.enchant.failed"));
		}
		return Ok(Text("commands.enchant.success." + ((list.Count == 1) ? "single" : "multiple"), Text("enchantment." + id.Replace(':', '.')) + " " + num, Names(list)), num2);
	}

	private MinecraftCommandResult Attribute(MinecraftCommandReader r)
	{
		MinecraftCommandTarget minecraftCommandTarget = Select(r, players: false, single: true)[0];
		string text = MinecraftCommandReader.NormalizeId(r.String());
		string text2 = r.String();
		MinecraftCommandAttributes minecraftCommandAttributes = minecraftCommandTarget.Transform.GetComponent<MinecraftCommandAttributes>();
		if (minecraftCommandAttributes == null)
		{
			minecraftCommandAttributes = minecraftCommandTarget.Transform.gameObject.AddComponent<MinecraftCommandAttributes>();
		}
		minecraftCommandAttributes.Bind(minecraftCommandTarget);
		minecraftCommandAttributes.Require(text);
		switch (text2)
		{
		case "get":
		{
			double num5 = (r.Has ? r.Double() : 1.0);
			r.End();
			double num6 = minecraftCommandAttributes.Get(text);
			return Ok("Value of attribute " + text + " for entity " + minecraftCommandTarget.Name + " is " + Format(num6), (int)(num6 * num5));
		}
		case "base":
			switch (r.String())
			{
			case "set":
			{
				double num4 = r.Double();
				r.End();
				minecraftCommandAttributes.SetBase(text, num4);
				return Ok("Base value of attribute " + text + " for entity " + minecraftCommandTarget.Name + " set to " + Format(num4));
			}
			case "reset":
				r.End();
				minecraftCommandAttributes.ResetBase(text);
				return Ok("Base value of attribute " + text + " for entity " + minecraftCommandTarget.Name + " reset");
			case "get":
			{
				double num3 = (r.Has ? r.Double() : 1.0);
				r.End();
				double @base = minecraftCommandAttributes.GetBase(text);
				return Ok("Base value of attribute " + text + " for entity " + minecraftCommandTarget.Name + " is " + Format(@base), (int)(@base * num3));
			}
			}
			break;
		case "modifier":
			switch (r.String())
			{
			case "add":
			{
				string text5 = MinecraftCommandReader.NormalizeId(r.String());
				double value = r.Double();
				string operation = r.String();
				r.End();
				minecraftCommandAttributes.Add(text, text5, value, operation);
				return Ok("Added modifier " + text5 + " to attribute " + text + " for entity " + minecraftCommandTarget.Name);
			}
			case "remove":
			{
				string text4 = MinecraftCommandReader.NormalizeId(r.String());
				r.End();
				minecraftCommandAttributes.Remove(text, text4);
				return Ok("Removed modifier " + text4 + " from attribute " + text + " for entity " + minecraftCommandTarget.Name);
			}
			case "value":
			{
				r.Literal("get");
				string text3 = MinecraftCommandReader.NormalizeId(r.String());
				double num = (r.Has ? r.Double() : 1.0);
				r.End();
				double num2 = minecraftCommandAttributes.Modifier(text, text3);
				return Ok("Value of modifier " + text3 + " on attribute " + text + " for entity " + minecraftCommandTarget.Name + " is " + Format(num2), (int)(num2 * num));
			}
			}
			break;
		}
		throw new MinecraftCommandException("Incorrect argument for command", r.Cursor);
	}

	private MinecraftCommandResult Damage(MinecraftCommandReader r)
	{
		MinecraftCommandTarget minecraftCommandTarget = Select(r, players: false, single: true)[0];
		float num = (float)r.Double(0.0, 3.4028234663852886E+38);
		string text = (r.Has ? MinecraftCommandReader.NormalizeId(r.String()) : "minecraft:generic");
		if (!MinecraftCommandRegistry.DamageTypes.Contains(text))
		{
			throw new MinecraftCommandException("Can't find element '" + text + "' of type 'minecraft:damage_type'");
		}
		Vector3? vector = null;
		bool livingNonPlayerSource = false;
		bool playerSource = false;
		bool creativeSource = false;
		string attackerName = null;
		string directEntityName = null;
		if (r.Has)
		{
			string text2 = r.String();
			if (text2 == "at")
			{
				vector = Position(r);
			}
			else
			{
				if (!(text2 == "by"))
				{
					throw new MinecraftCommandException("Expected literal at or by", r.Cursor);
				}
				MinecraftCommandTarget minecraftCommandTarget2 = Select(r, players: false, single: true)[0];
				vector = minecraftCommandTarget2.FeetPosition;
				livingNonPlayerSource = minecraftCommandTarget2.npc != null;
				playerSource = minecraftCommandTarget2.IsPlayer;
				creativeSource = minecraftCommandTarget2.IsPlayer && minecraftCommandTarget2.player.isCreative;
				attackerName = minecraftCommandTarget2.Name;
				if (r.Has)
				{
					r.Literal("from");
					MinecraftCommandTarget minecraftCommandTarget3 = Select(r, players: false, single: true)[0];
					directEntityName = minecraftCommandTarget2.Name;
					attackerName = minecraftCommandTarget3.Name;
					livingNonPlayerSource = minecraftCommandTarget3.npc != null;
					playerSource = minecraftCommandTarget3.IsPlayer;
					creativeSource = minecraftCommandTarget3.IsPlayer && minecraftCommandTarget3.player.isCreative;
				}
			}
		}
		r.End();
		bool flag;
		if (minecraftCommandTarget.IsPlayer)
		{
			MinecraftDeathMessageContext.Record(text, attackerName, directEntityName);
			flag = minecraftCommandTarget.player.GetComponent<MinecraftPlayerStats>().DamageByType(num, text, vector, livingNonPlayerSource);
		}
		else
		{
			flag = ((minecraftCommandTarget.npc != null) ? minecraftCommandTarget.npc.DamageByType(num, vector, text, playerSource) : minecraftCommandTarget.entity.Damage(num, text, vector, creativeSource));
		}
		if (!flag)
		{
			throw new MinecraftCommandException(Text("commands.damage.invulnerable"));
		}
		return Ok(Text("commands.damage.success", num, minecraftCommandTarget.Name));
	}

	private MinecraftCommandResult Kill(MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> list = (r.Has ? Select(r) : Self());
		r.End();
		foreach (MinecraftCommandTarget item in list)
		{
			if (item.IsPlayer)
			{
				item.player.GetComponent<MinecraftPlayerStats>().Damage(float.MaxValue, MinecraftPlayerStats.DamageKind.Void);
			}
			else if (item.npc != null)
			{
				item.npc.Kill();
			}
			else
			{
				item.entity.Kill();
			}
		}
		return Ok(Text("commands.kill.success." + ((list.Count == 1) ? "single" : "multiple"), Names(list)), list.Count);
	}

	private MinecraftCommandResult Teleport(MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> list = Self();
		MinecraftCommandTarget minecraftCommandTarget = null;
		if (!CoordinateToken(r.Peek))
		{
			List<MinecraftCommandTarget> list2 = Select(r);
			if (!r.Has)
			{
				if (list2.Count != 1)
				{
					throw new MinecraftCommandException(Text("argument.entity.toomany"));
				}
				minecraftCommandTarget = list2[0];
			}
			else
			{
				list = list2;
			}
		}
		Vector3 vector;
		if (minecraftCommandTarget != null)
		{
			vector = minecraftCommandTarget.FeetPosition;
		}
		else if (!CoordinateToken(r.Peek))
		{
			minecraftCommandTarget = Select(r, players: false, single: true)[0];
			vector = minecraftCommandTarget.FeetPosition;
		}
		else
		{
			vector = Position(r);
		}
		float? num = ((minecraftCommandTarget != null) ? new float?(MinecraftCommandSource.YawOf(minecraftCommandTarget)) : null);
		float? num2 = ((minecraftCommandTarget != null) ? new float?(minecraftCommandTarget.IsPlayer ? minecraftCommandTarget.player.minecraftCamera.GetComponent<MinecraftCamera>().xRotation : minecraftCommandTarget.Transform.eulerAngles.x) : null);
		if (r.Has)
		{
			if (r.Peek == "facing")
			{
				r.Read();
				Vector3 vector2;
				if (r.Peek == "entity")
				{
					r.Read();
					MinecraftCommandTarget minecraftCommandTarget2 = Select(r, players: false, single: true)[0];
					vector2 = minecraftCommandTarget2.FeetPosition;
					if (r.Has)
					{
						string text = r.String();
						if (text == "eyes")
						{
							vector2 += Vector3.up * (minecraftCommandTarget2.IsPlayer ? minecraftCommandTarget2.player.minecraftController.EyeHeight : 1.62f) * Manager.minecraftController.unitsPerBlock;
						}
						else if (text != "feet")
						{
							throw new MinecraftCommandException("Invalid entity anchor");
						}
					}
				}
				else
				{
					vector2 = Position(r);
				}
				Vector3 vector3 = vector2 - vector;
				num = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
				num2 = (0f - Mathf.Atan2(vector3.y, new Vector2(vector3.x, vector3.z).magnitude)) * 57.29578f;
			}
			else
			{
				MinecraftCommandReader minecraftCommandReader = new MinecraftCommandReader(ReadCoordinates(r, 2));
				num = 0f - (float)MinecraftCommandReader.Coordinate(minecraftCommandReader.String(), 0f - Source.Yaw);
				num2 = (float)MinecraftCommandReader.Coordinate(minecraftCommandReader.String(), Source.Pitch);
			}
		}
		r.End();
		float unitsPerBlock = Manager.minecraftController.unitsPerBlock;
		if (Mathf.Abs(vector.x / unitsPerBlock) > 30000000f || Mathf.Abs(vector.z / unitsPerBlock) > 30000000f || Mathf.Abs(vector.y / unitsPerBlock) > 20000000f)
		{
			throw new MinecraftCommandException(Text("commands.teleport.invalidPosition"));
		}
		foreach (MinecraftCommandTarget item in list)
		{
			if (item.IsPlayer)
			{
				item.player.GetComponent<MinecraftCushions>()?.Dismount();
				item.player.GetComponent<MinecraftBoats>()?.Dismount();
				item.player.GetComponent<MinecraftRails>()?.Dismount();
				item.player.GetComponent<MinecraftEntityWorld>()?.DismountHappyGhast();
				item.player.GetComponent<MinecraftEntityWorld>()?.DismountLlama();
				item.player.GetComponent<MinecraftEntityWorld>()?.DismountAnimal();
				item.player.minecraftController.Teleport(vector);
				if (num.HasValue)
				{
					item.Transform.rotation = Quaternion.Euler(0f, num.Value, 0f);
				}
				if (num2.HasValue)
				{
					item.player.minecraftCamera.GetComponent<MinecraftCamera>().SyncRotation(num2.Value);
				}
				item.player.minecraftCamera.GetComponent<MinecraftCamera>().SnapToTarget();
				continue;
			}
			if (item.npc != null)
			{
				Manager.GetComponent<MinecraftBoats>()?.DismountNpc(item.npc);
				Manager.GetComponent<MinecraftEntityWorld>()?.DismountHappyGhastNpc(item.npc);
				item.npc.TeleportFeet(vector);
			}
			else
			{
				item.entity.TeleportFeet(vector);
			}
			if (num.HasValue)
			{
				MinecraftBoat component = item.Transform.GetComponent<MinecraftBoat>();
				MinecraftMinecart component2 = item.Transform.GetComponent<MinecraftMinecart>();
				if (component != null)
				{
					component.Owner.SetYaw(component.Data, num.Value);
				}
				else if (component2 != null)
				{
					component2.Data.yaw = num.Value;
					component2.Owner.TeleportCart(component2.Data, vector);
				}
				else
				{
					item.Transform.rotation = Quaternion.Euler(0f, num.Value, 0f);
				}
			}
		}
		if (minecraftCommandTarget == null)
		{
			return Ok(Text("commands.teleport.success.location." + ((list.Count == 1) ? "single" : "multiple"), Names(list), Format(vector.x / unitsPerBlock), Format(vector.y / unitsPerBlock), Format(vector.z / unitsPerBlock)), list.Count);
		}
		return Ok(Text("commands.teleport.success.entity." + ((list.Count == 1) ? "single" : "multiple"), Names(list), minecraftCommandTarget.Name), list.Count);
	}

	public Vector3 Position(MinecraftCommandReader r)
	{
		string text = r.Read().text;
		string text2 = r.Read().text;
		string text3 = r.Read().text;
		float unitsPerBlock = Manager.minecraftController.unitsPerBlock;
		Vector3 vector = Source.Position / unitsPerBlock;
		if (text.StartsWith("^") || text2.StartsWith("^") || text3.StartsWith("^"))
		{
			if (!text.StartsWith("^") || !text2.StartsWith("^") || !text3.StartsWith("^"))
			{
				throw new MinecraftCommandException("Cannot mix world & local coordinates");
			}
			Quaternion quaternion = Quaternion.Euler(0f, Source.Yaw, 0f) * Quaternion.Euler(Source.Pitch, 0f, 0f);
			vector = Source.AnchoredPosition(unitsPerBlock) / unitsPerBlock;
			Vector3 vector2 = new Vector3(0f - (float)MinecraftCommandReader.Coordinate(text, 0.0), (float)MinecraftCommandReader.Coordinate(text2, 0.0), (float)MinecraftCommandReader.Coordinate(text3, 0.0));
			return (vector + quaternion * vector2) * unitsPerBlock;
		}
		return new Vector3((float)MinecraftCommandReader.Coordinate(text, vector.x, center: true), (float)MinecraftCommandReader.Coordinate(text2, vector.y), (float)MinecraftCommandReader.Coordinate(text3, vector.z, center: true)) * unitsPerBlock;
	}

	private static bool CoordinateToken(string text)
	{
		if (text.Length > 0)
		{
			if (text[0] != '~' && text[0] != '^' && text[0] != '-' && text[0] != '+' && text[0] != '.')
			{
				return char.IsDigit(text[0]);
			}
			return true;
		}
		return false;
	}

	private MinecraftCommandResult Experience(MinecraftCommandReader r)
	{
		string text = r.String();
		if (!new string[3] { "add", "set", "query" }.Contains(text))
		{
			throw new MinecraftCommandException("Expected literal add, set or query", r.Cursor);
		}
		List<MinecraftCommandTarget> list = Select(r, players: true, text == "query");
		int amount = ((!(text == "query")) ? r.Int((!(text == "set")) ? int.MinValue : 0) : 0);
		string text2 = (r.Has ? r.String() : ((text == "query") ? "" : "points"));
		if (text2 != "points" && text2 != "levels")
		{
			throw new MinecraftCommandException("Expected literal points or levels", r.Cursor);
		}
		r.End();
		if (text == "query")
		{
			MinecraftExperience component = list[0].player.GetComponent<MinecraftExperience>();
			int num = ((text2 == "levels") ? component.Level : component.Points);
			return Ok(Text("commands.experience.query." + text2, list[0].Name, num), num);
		}
		if (text == "set" && text2 == "points" && list.All((MinecraftCommandTarget t) => amount >= MinecraftExperience.CostForLevel(t.player.GetComponent<MinecraftExperience>().Level)))
		{
			throw new MinecraftCommandException(Text("commands.experience.set.points.invalid"));
		}
		foreach (MinecraftCommandTarget item in list)
		{
			MinecraftExperience component2 = item.player.GetComponent<MinecraftExperience>();
			if (text == "add")
			{
				if (text2 == "levels")
				{
					component2.AddLevels(amount);
				}
				else
				{
					component2.AddPoints(amount);
				}
			}
			else if (text2 == "levels")
			{
				component2.SetLevels(amount);
			}
			else
			{
				component2.SetPoints(amount);
			}
		}
		return Ok(Text("commands.experience." + text + "." + text2 + ".success." + ((list.Count == 1) ? "single" : "multiple"), amount, Names(list)), list.Count);
	}

	private MinecraftCommandResult Difficulty(MinecraftCommandReader r)
	{
		MinecraftPlayerStats component = Manager.GetComponent<MinecraftPlayerStats>();
		if (!r.Has)
		{
			return Ok(Text("commands.difficulty.query", Text("options.difficulty." + component.difficulty.ToString().ToLowerInvariant())), (int)component.difficulty);
		}
		string text = r.String();
		r.End();
		if (!new string[4] { "peaceful", "easy", "normal", "hard" }.Contains(text))
		{
			throw new MinecraftCommandException("Incorrect argument for command");
		}
		MinecraftPlayerStats.Difficulty difficulty = (MinecraftPlayerStats.Difficulty)Enum.Parse(typeof(MinecraftPlayerStats.Difficulty), text, ignoreCase: true);
		if (MinecraftSessionOptions.IsHardcore && difficulty != MinecraftPlayerStats.Difficulty.Hard)
		{
			throw new MinecraftCommandException("Difficulty is locked to Hard in Hardcore.");
		}
		if (component.difficulty == difficulty)
		{
			throw new MinecraftCommandException(Text("commands.difficulty.failure", Text("options.difficulty." + text)));
		}
		component.difficulty = difficulty;
		return Ok(Text("commands.difficulty.success", Text("options.difficulty." + text)), (int)difficulty);
	}

	private MinecraftCommandResult GameRule(MinecraftCommandReader r)
	{
		string text = MinecraftCommandReader.NormalizeId(r.String());
		if (!text.StartsWith("minecraft:", StringComparison.Ordinal))
		{
			throw new MinecraftCommandException("Unknown or unavailable game rule '" + text + "'");
		}
		text = text.Substring(10);
		if (!MinecraftCommandRules.Keys.Contains(text))
		{
			throw new MinecraftCommandException("Unknown or unavailable game rule '" + text + "'");
		}
		if (MinecraftCommandRules.IsInteger(text))
		{
			int @int = MinecraftCommandRules.GetInt(text);
			if (!r.Has)
			{
				return Ok(Text("commands.gamerule.query", text, @int), @int);
			}
			int num = r.Int((text == "max_block_modifications") ? 1 : 0);
			r.End();
			if (@int == num)
			{
				throw new MinecraftCommandException(Text("commands.gamerule.not_set", text, num));
			}
			MinecraftCommandRules.SetInt(text, num);
			return Ok(Text("commands.gamerule.set", text, num), num);
		}
		bool @bool = MinecraftCommandRules.GetBool(text);
		if (!r.Has)
		{
			return Ok(Text("commands.gamerule.query", text, @bool.ToString().ToLowerInvariant()), @bool ? 1 : 0);
		}
		bool flag = r.Bool();
		r.End();
		if (@bool == flag)
		{
			throw new MinecraftCommandException(Text("commands.gamerule.not_set", text, flag.ToString().ToLowerInvariant()));
		}
		MinecraftCommandRules.SetBool(text, flag);
		return Ok(Text("commands.gamerule.set", text, flag.ToString().ToLowerInvariant()), flag ? 1 : 0);
	}

	private MinecraftCommandResult Tag(MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> list = Select(r);
		string text = r.String();
		if (text == "list")
		{
			r.End();
			string[] array = list.SelectMany((MinecraftCommandTarget t) => t.Tags.Tags).Distinct().ToArray();
			return Ok(Text("commands.tag.list." + ((list.Count == 1) ? "single" : "multiple") + "." + ((array.Length == 0) ? "empty" : "success"), Names(list), array.Length, string.Join(", ", array)), array.Length);
		}
		if (text != "add" && text != "remove")
		{
			throw new MinecraftCommandException("Expected literal add, remove or list", r.Cursor);
		}
		string text2 = r.String();
		r.End();
		int num = 0;
		foreach (MinecraftCommandTarget item in list)
		{
			if (text == "add")
			{
				if (item.Tags.Tags.Count < 1024 && item.Tags.Tags.Add(text2))
				{
					num++;
				}
			}
			else if (item.Tags.Tags.Remove(text2))
			{
				num++;
			}
		}
		if (num == 0)
		{
			throw new MinecraftCommandException(Text("commands.tag." + text + ".failed"));
		}
		return Ok(Text("commands.tag." + text + ".success." + ((list.Count == 1) ? "single" : "multiple"), text2, Names(list)), num);
	}

	private MinecraftCommandResult Message(string command, MinecraftCommandReader r)
	{
		List<MinecraftCommandTarget> targets = null;
		switch (command)
		{
		case "tell":
		case "msg":
		case "w":
		case "tellraw":
			targets = Select(r, players: true);
			break;
		}
		if (!r.Has)
		{
			r.Read();
		}
		string text = r.Input.Substring(r.Cursor);
		r.Index = r.Tokens.Count;
		if (command == "tellraw")
		{
			text = TextComponent(text);
		}
		string text2 = ((Source.Executor != null) ? Source.Executor.Name : Source.Name);
		string text3 = command switch
		{
			"tellraw" => text, 
			"me" => "* " + text2 + " " + text, 
			"say" => "[" + text2 + "] " + text, 
			_ => "You whisper to " + Names(targets) + ": " + text, 
		};
		if (Source.MessageSink != null)
		{
			switch (command)
			{
			case "tell":
			case "msg":
			case "w":
				text3 = text2 + " whispers to you: " + text;
				break;
			}
			Source.MessageSink(text3);
			return Ok("");
		}
		return Ok(text3);
	}

	public static MinecraftItemStack ParseItem(MinecraftCommandToken token)
	{
		try
		{
			return ParseItemCore(token);
		}
		catch (MinecraftCommandException ex)
		{
			if (ex.Cursor >= 0)
			{
				throw;
			}
			throw new MinecraftCommandException(ex.Message, token.start + Math.Max(0, token.text.IndexOf('[')));
		}
	}

	private static MinecraftItemStack ParseItemCore(MinecraftCommandToken token)
	{
		string text = token.text;
		int num = text.IndexOf('[');
		string text2 = ((num < 0) ? text : text.Substring(0, num));
		string text3 = MinecraftCommandReader.NormalizeId(text2);
		if (!text2.Contains(":") && !MinecraftItemRegistry.TryGet(text3, out var definition) && MinecraftItemRegistry.TryGet("school:" + text2, out definition))
		{
			text3 = definition.id;
		}
		if (!MinecraftItemRegistry.TryGet(text3, out definition))
		{
			throw new MinecraftCommandException(Text("argument.item.id.invalid", text3), token.start);
		}
		MinecraftItemStack minecraftItemStack = new MinecraftItemStack(text3);
		if (num >= 0)
		{
			if (text[text.Length - 1] != ']')
			{
				throw new MinecraftCommandException("Expected ']'", token.end);
			}
			List<string> list = MinecraftCommandReader.SplitTopLevel(text.Substring(num + 1, text.Length - num - 2), ',');
			for (int i = 0; i < list.Count; i++)
			{
				string text4 = list[i];
				if (text4.Length == 0)
				{
					if (i != list.Count - 1)
					{
						throw new MinecraftCommandException("Expected component", token.start + num + 1);
					}
					continue;
				}
				bool num2 = text4[0] == '!';
				int num3 = text4.IndexOf('=');
				string text5 = MinecraftCommandReader.NormalizeId(num2 ? text4.Substring(1) : ((num3 >= 0) ? text4.Substring(0, num3).Trim() : text4));
				if (minecraftItemStack.components.ContainsKey(text5))
				{
					throw new MinecraftCommandException("Repeated component '" + text5 + "'", token.start + num + 1);
				}
				if (num2)
				{
					throw new MinecraftCommandException("Removing component '" + text5 + "' is not supported by the school item system", token.start + num + 1);
				}
				if (num3 < 0)
				{
					throw new MinecraftCommandException("Expected '='", token.start + num + 1);
				}
				string text6 = text4.Substring(num3 + 1).Trim();
				if (!new string[26]
				{
					"minecraft:damage", "minecraft:max_damage", "minecraft:repair_cost", "minecraft:max_stack_size", "minecraft:enchantments", "minecraft:stored_enchantments", "minecraft:dyed_color", "minecraft:suspicious_stew_effects", "minecraft:unbreakable", "minecraft:custom_name",
					"minecraft:potion_contents", "minecraft:potion_duration_scale", "minecraft:fireworks", "minecraft:banner_patterns", "minecraft:base_color", "minecraft:debug_stick_state", "minecraft:container", "minecraft:jukebox_playable", "minecraft:instrument", "minecraft:painting/variant",
					"minecraft:bucket_entity_data", "minecraft:sulfur_cube_content", "minecraft:axolotl/variant", "minecraft:salmon/size", "minecraft:pot_decorations", "minecraft:brewing_fuel"
				}.Contains(text5))
				{
					throw new MinecraftCommandException("Component '" + text5 + "' is not supported by the school item system", token.start + num + 1);
				}
				switch (text5)
				{
				case "minecraft:enchantments":
				case "minecraft:stored_enchantments":
					foreach (KeyValuePair<string, string> item in ComponentMap(text6))
					{
						string text7 = MinecraftCommandReader.NormalizeId(item.Key);
						if (MinecraftCommandRegistry.GetEnchantment(text7) == null)
						{
							throw new MinecraftCommandException("Unknown enchantment '" + text7 + "'");
						}
						if (!TrySnbtInt(item.Value, out var value2) || value2 < 1 || value2 > 255)
						{
							throw new MinecraftCommandException("Enchantment level must be between 1 and 255");
						}
						if (text5 == "minecraft:enchantments")
						{
							minecraftItemStack.enchantments[text7] = value2;
						}
					}
					break;
				case "minecraft:damage":
				case "minecraft:max_damage":
				case "minecraft:max_stack_size":
				case "minecraft:repair_cost":
				{
					if (!TrySnbtInt(text6, out var value) || value < ((!(text5 == "minecraft:damage") && !(text5 == "minecraft:repair_cost")) ? 1 : 0) || (text5 == "minecraft:max_stack_size" && value > 99))
					{
						throw new MinecraftCommandException("Invalid value for component '" + text5 + "'");
					}
					if (text5 == "minecraft:damage")
					{
						minecraftItemStack.damage = value;
					}
					text6 = value.ToString(CultureInfo.InvariantCulture);
					break;
				}
				case "minecraft:custom_name":
				case "minecraft:item_name":
					TextComponent(text6);
					break;
				case "minecraft:potion_contents":
					ValidatePotion(text6);
					break;
				case "minecraft:potion_duration_scale":
					ValidatePotionDurationScale(text6);
					break;
				case "minecraft:fireworks":
					ValidateFireworks(text6);
					break;
				case "minecraft:suspicious_stew_effects":
					MinecraftItemUse.StewEffects(new MinecraftItemStack("suspicious_stew")
					{
						components = { [text5] = text6 }
					}).ToArray();
					break;
				case "minecraft:dyed_color":
				{
					if (!MinecraftItemTintTextures.TryRgbColor(text6, out var _))
					{
						throw new MinecraftCommandException("Expected an integer color or a three-channel RGB vector");
					}
					break;
				}
				case "minecraft:banner_patterns":
					MinecraftBanner.ParsePatterns(text6);
					break;
				case "minecraft:base_color":
					MinecraftBanner.ParseColor(text6);
					break;
				case "minecraft:container":
					MinecraftContainerContents.Parse(text6);
					break;
				case "minecraft:pot_decorations":
					MinecraftPotDecorations.Parse(text6);
					break;
				case "minecraft:brewing_fuel":
				{
					MinecraftContainers.DecodeBrewingFuel(text6, out var _, out var _);
					break;
				}
				case "minecraft:jukebox_playable":
					if (!MinecraftContainerData.ValidSong(text6))
					{
						throw new MinecraftCommandException("Unknown jukebox song");
					}
					break;
				case "minecraft:debug_stick_state":
					MinecraftDebugStick.ValidateComponent(text6);
					break;
				case "minecraft:painting/variant":
					text6 = "\"" + MinecraftPaintings.ValidateVariant(text6) + "\"";
					break;
				case "minecraft:bucket_entity_data":
					ComponentMap(text6);
					break;
				case "minecraft:sulfur_cube_content":
					MinecraftContainerContents.DecodeItem(text6);
					break;
				case "minecraft:axolotl/variant":
					MobVariant(text6, "lucy", "wild", "gold", "cyan", "blue");
					break;
				case "minecraft:salmon/size":
					MobVariant(text6, "small", "medium", "large");
					break;
				case "minecraft:instrument":
					text6 = "\"" + MinecraftInstruments.Validate(text6) + "\"";
					break;
				case "minecraft:unbreakable":
					if (ComponentMap(text6).Count != 0)
					{
						throw new MinecraftCommandException("Unbreakable is an empty component: use unbreakable={}");
					}
					break;
				}
				minecraftItemStack.components[text5] = text6;
			}
		}
		if (minecraftItemStack.MaxDamage > 0 && minecraftItemStack.MaxStack > 1)
		{
			throw new MinecraftCommandException("Item cannot have both max_damage and max_stack_size greater than 1");
		}
		return minecraftItemStack;
	}

	private static void ValidatePotion(string raw)
	{
		Dictionary<string, string> dictionary = MinecraftItemUse.PotionContents(raw);
		if (dictionary.Keys.Any((string k) => k != "potion" && k != "custom_effects" && k != "custom_color"))
		{
			throw new MinecraftCommandException("That potion component field is not supported by the school potion system");
		}
		if (dictionary.TryGetValue("potion", out var value))
		{
			string text = MinecraftCommandReader.NormalizeId(SnbtString(value));
			if (MinecraftItemUse.FindPotion(text) == null)
			{
				throw new MinecraftCommandException("Unknown potion '" + text + "'");
			}
		}
		if (dictionary.TryGetValue("custom_color", out value) && !TrySnbtInt(value, out var _))
		{
			throw new MinecraftCommandException("Invalid potion color");
		}
		if (!dictionary.TryGetValue("custom_effects", out value))
		{
			return;
		}
		if (value.Length < 2 || value[0] != '[' || value[value.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Expected list of custom potion effects");
		}
		foreach (string item in MinecraftCommandReader.SplitTopLevel(value.Substring(1, value.Length - 2), ','))
		{
			if (item.Length == 0)
			{
				continue;
			}
			Dictionary<string, string> dictionary2 = ComponentMap(item);
			if (dictionary2.Keys.Any((string k) => k != "id" && k != "duration" && k != "amplifier" && k != "show_particles" && k != "ambient" && k != "show_icon"))
			{
				throw new MinecraftCommandException("That custom potion effect field is not supported by the school effect system");
			}
			if (!dictionary2.TryGetValue("id", out var value3) || !MinecraftPlayerEffects.IsValid(SnbtString(value3)))
			{
				throw new MinecraftCommandException("Unknown or missing potion effect id");
			}
			if (dictionary2.TryGetValue("duration", out value3) && !TrySnbtInt(value3, out var value4))
			{
				throw new MinecraftCommandException("Invalid effect duration");
			}
			if (dictionary2.TryGetValue("amplifier", out value3) && (!TrySnbtInt(value3, out value4) || value4 < 0 || value4 > 255))
			{
				throw new MinecraftCommandException("Effect amplifier must be between 0 and 255");
			}
			string[] array = new string[3] { "show_particles", "ambient", "show_icon" };
			foreach (string text2 in array)
			{
				if (dictionary2.TryGetValue(text2, out value3) && value3 != "true" && value3 != "false" && value3 != "1b" && value3 != "0b")
				{
					throw new MinecraftCommandException("Invalid " + text2 + " boolean");
				}
			}
		}
	}

	public static bool TrySnbtInt(string text, out int value)
	{
		value = 0;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		char c = text[text.Length - 1];
		if ("bBsSlL".IndexOf(c) >= 0)
		{
			text = text.Substring(0, text.Length - 1);
		}
		if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value))
		{
			return false;
		}
		switch (c)
		{
		case 'B':
		case 'b':
			if (value >= -128)
			{
				return value <= 127;
			}
			return false;
		case 'S':
		case 's':
			if (value >= -32768)
			{
				return value <= 32767;
			}
			return false;
		default:
			return true;
		}
	}

	public static Dictionary<string, string> ComponentMap(string raw)
	{
		if (raw.Length < 2 || raw[0] != '{' || raw[raw.Length - 1] != '}')
		{
			throw new MinecraftCommandException("Expected compound tag");
		}
		MinecraftCommandReader.Tokenize(raw);
		List<string> list = MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ',');
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < list.Count; i++)
		{
			string text = list[i];
			if (text.Length == 0)
			{
				if (i != list.Count - 1)
				{
					throw new MinecraftCommandException("Expected compound key");
				}
				continue;
			}
			int num = -1;
			char c = '\0';
			bool flag = false;
			for (int j = 0; j < text.Length; j++)
			{
				char c2 = text[j];
				if (c != 0)
				{
					if (flag)
					{
						flag = false;
					}
					else if (c2 == '\\')
					{
						flag = true;
					}
					else if (c2 == c)
					{
						c = '\0';
					}
					continue;
				}
				switch (c2)
				{
				case '"':
				case '\'':
					c = c2;
					continue;
				case ':':
					break;
				default:
					continue;
				}
				num = j;
				break;
			}
			if (num < 1)
			{
				throw new MinecraftCommandException("Expected ':'");
			}
			string text2 = SnbtString(text.Substring(0, num).Trim(), mapKey: true);
			if (text2.Length == 0)
			{
				throw new MinecraftCommandException("Empty compound key");
			}
			if (dictionary.ContainsKey(text2))
			{
				throw new MinecraftCommandException("Duplicate key '" + text2 + "'");
			}
			string text3 = text.Substring(num + 1).Trim();
			if (text3.Length == 0)
			{
				throw new MinecraftCommandException("Expected value for '" + text2 + "'");
			}
			dictionary[text2] = text3;
		}
		return dictionary;
	}

	private static string Format(double n)
	{
		return n.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private MinecraftCommandResult ExecuteContext(MinecraftCommandReader reader)
	{
		List<ExecuteStep> list = new List<ExecuteStep>();
		string text = null;
		int num = 0;
		bool flag = false;
		while (reader.Has)
		{
			MinecraftCommandToken minecraftCommandToken = reader.Read();
			ExecuteStep executeStep = new ExecuteStep
			{
				kind = minecraftCommandToken.text
			};
			switch (executeStep.kind)
			{
			case "run":
			{
				if (!reader.Has)
				{
					reader.Read();
				}
				num = reader.Cursor;
				text = reader.Input.Substring(num);
				string peek = reader.Peek;
				if (!Usage.ContainsKey(peek))
				{
					throw new MinecraftCommandException("Unknown or incomplete command, see below for error", num);
				}
				MinecraftCommandResult minecraftCommandResult = new MinecraftCommandDispatcher(Manager, Source, executionDepth + 1, validate: true).Execute(text);
				if (!minecraftCommandResult.success)
				{
					throw new MinecraftCommandException(minecraftCommandResult.message, (minecraftCommandResult.cursor < 0) ? num : (num + minecraftCommandResult.cursor));
				}
				reader.Index = reader.Tokens.Count;
				break;
			}
			case "as":
			case "at":
				executeStep.target = reader.Read();
				ValidateExecuteSelector(executeStep.target);
				flag = true;
				break;
			case "positioned":
			case "rotated":
				if (reader.Peek == "as")
				{
					reader.Read();
					executeStep.argument = "as";
					executeStep.target = reader.Read();
					ValidateExecuteSelector(executeStep.target);
					flag = true;
				}
				else
				{
					if (reader.Peek == "over")
					{
						throw new MinecraftCommandException("Heightmap positioning requires a Minecraft world service that this school does not provide", reader.Cursor);
					}
					executeStep.coordinates = ReadCoordinates(reader, (executeStep.kind == "rotated") ? 2 : 3);
				}
				break;
			case "facing":
				if (reader.Peek == "entity")
				{
					reader.Read();
					executeStep.argument = "entity";
					executeStep.target = reader.Read();
					ValidateExecuteSelector(executeStep.target);
					executeStep.eyes = ReadAnchor(reader);
					flag = true;
				}
				else
				{
					executeStep.coordinates = ReadCoordinates(reader, 3);
				}
				break;
			case "anchored":
				executeStep.eyes = ReadAnchor(reader);
				break;
			case "align":
				executeStep.argument = reader.String();
				if (executeStep.argument.Length == 0 || executeStep.argument.Any((char c) => "xyz".IndexOf(c) < 0) || executeStep.argument.Distinct().Count() != executeStep.argument.Length)
				{
					throw new MinecraftCommandException("Invalid swizzle, expected combination of x, y and z", reader.Cursor);
				}
				break;
			case "if":
			case "unless":
				executeStep.argument = reader.String();
				if (executeStep.argument != "entity")
				{
					throw new MinecraftCommandException("Execute condition '" + executeStep.argument + "' requires a Minecraft world data service that this school does not provide", reader.Cursor);
				}
				executeStep.target = reader.Read();
				ValidateExecuteSelector(executeStep.target);
				flag = true;
				break;
			case "store":
			case "in":
			case "summon":
			case "on":
				throw new MinecraftCommandException("Execute branch '" + executeStep.kind + "' requires a Minecraft world service that this school does not provide", minecraftCommandToken.start);
			default:
				throw new MinecraftCommandException("Incorrect argument for command", minecraftCommandToken.start);
			}
			if (text != null)
			{
				break;
			}
			list.Add(executeStep);
		}
		if (text == null && (list.Count == 0 || (list.Last().kind != "if" && list.Last().kind != "unless")))
		{
			throw new MinecraftCommandException("Unknown or incomplete command, see below for error", reader.Cursor);
		}
		if (syntaxOnly)
		{
			return Ok("", 0);
		}
		List<MinecraftCommandSource> list2 = new List<MinecraftCommandSource> { Source.Copy() };
		int num2 = 0;
		foreach (ExecuteStep item in list)
		{
			List<MinecraftCommandSource> list3 = new List<MinecraftCommandSource>();
			num2 = 0;
			foreach (MinecraftCommandSource item2 in list2)
			{
				if (item.kind == "if" || item.kind == "unless")
				{
					int count = SelectContext(item2, item.target).Count;
					if ((item.kind == "if") ? (count > 0) : (count == 0))
					{
						list3.Add(item2);
						num2 += ((!(item.kind == "if")) ? 1 : count);
					}
					continue;
				}
				if (item.kind == "as" || item.kind == "at" || item.argument == "as" || item.argument == "entity")
				{
					foreach (MinecraftCommandTarget item3 in SelectContext(item2, item.target))
					{
						MinecraftCommandSource minecraftCommandSource = item2.Copy();
						if (item.kind == "as")
						{
							minecraftCommandSource.Executor = item3;
						}
						else if (item.kind == "at")
						{
							minecraftCommandSource.Position = item3.FeetPosition;
							minecraftCommandSource.Yaw = MinecraftCommandSource.YawOf(item3);
							minecraftCommandSource.Pitch = MinecraftCommandSource.PitchOf(item3);
						}
						else if (item.kind == "positioned")
						{
							minecraftCommandSource.Position = item3.FeetPosition;
						}
						else if (item.kind == "rotated")
						{
							minecraftCommandSource.Yaw = MinecraftCommandSource.YawOf(item3);
							minecraftCommandSource.Pitch = MinecraftCommandSource.PitchOf(item3);
						}
						else
						{
							Face(minecraftCommandSource, item3.FeetPosition + (item.eyes ? (Vector3.up * MinecraftCommandSource.EyeHeight(item3) * Manager.minecraftController.unitsPerBlock) : Vector3.zero));
						}
						list3.Add(minecraftCommandSource);
					}
				}
				else
				{
					MinecraftCommandSource minecraftCommandSource2 = item2.Copy();
					MinecraftCommandDispatcher minecraftCommandDispatcher = new MinecraftCommandDispatcher(Manager, item2, executionDepth + 1);
					if (item.kind == "positioned")
					{
						minecraftCommandSource2.Position = minecraftCommandDispatcher.Position(new MinecraftCommandReader(item.coordinates));
						minecraftCommandSource2.Eyes = false;
					}
					else if (item.kind == "rotated")
					{
						MinecraftCommandReader minecraftCommandReader = new MinecraftCommandReader(item.coordinates);
						minecraftCommandSource2.Yaw = 0f - (float)MinecraftCommandReader.Coordinate(minecraftCommandReader.String(), 0f - item2.Yaw);
						minecraftCommandSource2.Pitch = (float)MinecraftCommandReader.Coordinate(minecraftCommandReader.String(), item2.Pitch);
					}
					else if (item.kind == "facing")
					{
						Face(minecraftCommandSource2, minecraftCommandDispatcher.Position(new MinecraftCommandReader(item.coordinates)));
					}
					else if (item.kind == "anchored")
					{
						minecraftCommandSource2.Eyes = item.eyes;
					}
					else if (item.kind == "align")
					{
						float unitsPerBlock = Manager.minecraftController.unitsPerBlock;
						Vector3 vector = minecraftCommandSource2.Position / unitsPerBlock;
						string argument = item.argument;
						for (int i = 0; i < argument.Length; i++)
						{
							int index = argument[i] switch
							{
								'y' => 1, 
								'x' => 0, 
								_ => 2, 
							};
							vector[index] = Mathf.Floor(vector[index]);
						}
						minecraftCommandSource2.Position = vector * unitsPerBlock;
					}
					list3.Add(minecraftCommandSource2);
				}
				if (list3.Count <= 65536)
				{
					continue;
				}
				throw new MinecraftCommandException("Command execution exceeded the maximum number of forks");
			}
			list2 = list3;
		}
		if (text == null)
		{
			if (list2.Count == 0)
			{
				throw new MinecraftCommandException(Text("commands.execute.conditional.fail"));
			}
			MinecraftCommandResult minecraftCommandResult2 = Ok((list.Last().kind == "unless") ? Text("commands.execute.conditional.pass") : Text("commands.execute.conditional.pass_count", num2), num2);
			reportResult = false;
			{
				foreach (MinecraftCommandSource item4 in list2)
				{
					item4.ResultCallback?.Invoke(minecraftCommandResult2);
				}
				return minecraftCommandResult2;
			}
		}
		reportResult = false;
		if (list2.Count == 0)
		{
			return Ok("", 0);
		}
		int num3 = 0;
		int num4 = 0;
		List<string> list4 = new List<string>();
		MinecraftCommandResult result = new MinecraftCommandResult(success: false, "Conditional test failed", 0);
		foreach (MinecraftCommandSource item5 in list2)
		{
			MinecraftCommandResult minecraftCommandResult3 = new MinecraftCommandDispatcher(Manager, item5, executionDepth + 1).Execute(text);
			if (minecraftCommandResult3.success)
			{
				num3++;
				num4 += minecraftCommandResult3.value;
				if (!string.IsNullOrEmpty(minecraftCommandResult3.message))
				{
					list4.Add(minecraftCommandResult3.message);
				}
			}
			else
			{
				result = minecraftCommandResult3;
				if (result.cursor >= 0)
				{
					result.cursor += num;
				}
			}
		}
		if (num3 == 0)
		{
			return result;
		}
		return Ok(string.Join("\n", list4), flag ? num3 : num4);
	}

	private void ValidateExecuteSelector(MinecraftCommandToken token)
	{
		MinecraftCommandTarget.Select(Manager, token, playersOnly: false, single: false, Source, allowEmpty: true);
	}

	private List<MinecraftCommandTarget> SelectContext(MinecraftCommandSource context, MinecraftCommandToken token)
	{
		return MinecraftCommandTarget.Select(Manager, token, playersOnly: false, single: false, context, allowEmpty: true);
	}

	private static bool ReadAnchor(MinecraftCommandReader reader)
	{
		MinecraftCommandToken minecraftCommandToken = reader.Read();
		if (minecraftCommandToken.text != "eyes" && minecraftCommandToken.text != "feet")
		{
			throw new MinecraftCommandException("Invalid entity anchor", minecraftCommandToken.start);
		}
		return minecraftCommandToken.text == "eyes";
	}

	private static string ReadCoordinates(MinecraftCommandReader reader, int count)
	{
		List<string> list = new List<string>();
		bool flag = false;
		for (int i = 0; i < count; i++)
		{
			MinecraftCommandToken minecraftCommandToken = reader.Read();
			bool flag2 = minecraftCommandToken.text.StartsWith("^");
			if (i == 0)
			{
				flag = flag2;
			}
			if (count == 2 && flag2)
			{
				throw new MinecraftCommandException("Local coordinates cannot be used for rotation", minecraftCommandToken.start);
			}
			if (flag != flag2)
			{
				throw new MinecraftCommandException("Cannot mix world & local coordinates", minecraftCommandToken.start);
			}
			try
			{
				MinecraftCommandReader.Coordinate(minecraftCommandToken.text, 0.0);
			}
			catch (MinecraftCommandException ex)
			{
				throw new MinecraftCommandException(ex.Message, minecraftCommandToken.start);
			}
			list.Add(minecraftCommandToken.text);
		}
		return string.Join(" ", list);
	}

	private void Face(MinecraftCommandSource source, Vector3 destination)
	{
		Vector3 vector = destination - source.AnchoredPosition(Manager.minecraftController.unitsPerBlock);
		source.Yaw = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		source.Pitch = (0f - Mathf.Atan2(vector.y, new Vector2(vector.x, vector.z).magnitude)) * 57.29578f;
	}

	private static bool ValidateMobData(string id, string key, string raw)
	{
		if (ValidateCommonMobNbt(id, key, raw))
		{
			return true;
		}
		switch (key)
		{
		case "CustomName":
			TextComponent(raw);
			return true;
		case "CustomNameVisible":
		case "PersistenceRequired":
			RequireMobBool(key, raw);
			return true;
		default:
		{
			if (id == "minecraft:creaking" && key == "home_pos")
			{
				MobBlockPos(raw);
				return true;
			}
			if (id == "minecraft:villager" || id == "minecraft:zombie_villager")
			{
				if (key == "VillagerData")
				{
					foreach (KeyValuePair<string, string> item in ComponentMap(raw))
					{
						if (item.Key == "profession")
						{
							MobVariant(item.Value, VillagerProfessions);
							continue;
						}
						if (item.Key == "type")
						{
							MobVariant(item.Value, VillagerTypes);
							continue;
						}
						if (item.Key == "level")
						{
							RequireMobInt("VillagerData.level", item.Value, 1, int.MaxValue);
							continue;
						}
						throw new MinecraftCommandException("Unknown VillagerData field '" + item.Key + "'");
					}
					return true;
				}
				if (key == "Xp" || (id == "minecraft:villager" && (key == "FoodLevel" || key == "RestocksToday")))
				{
					RequireMobInt(key, raw, 0, int.MaxValue);
					return true;
				}
				if (id == "minecraft:villager" && key == "LastRestock")
				{
					RequireMobLong(key, raw);
					return true;
				}
			}
			if (id == "minecraft:copper_golem")
			{
				if (key == "weather_state")
				{
					MobVariant(raw, "unaffected", "exposed", "weathered", "oxidized");
					return true;
				}
				if (key == "next_weather_age")
				{
					RequireMobLong(key, raw);
					return true;
				}
			}
			if (id == "minecraft:sulfur_cube")
			{
				switch (key)
				{
				case "from_bucket":
					RequireMobBool(key, raw);
					return true;
				case "pickup_timer":
					RequireMobInt(key, raw, 0, int.MaxValue);
					return true;
				case "fuse":
					RequireMobInt(key, raw, -1, int.MaxValue);
					return true;
				}
			}
			if (MinecraftEntityWorld.IsUtilityMob(id) && key == "equipment")
			{
				using (Dictionary<string, string>.Enumerator enumerator = ComponentMap(raw).GetEnumerator())
				{
					KeyValuePair<string, string> current2;
					for (; enumerator.MoveNext(); MinecraftContainerContents.DecodeItem(current2.Value))
					{
						current2 = enumerator.Current;
						bool num;
						if (!(id == "minecraft:sulfur_cube"))
						{
							if (current2.Key == "mainhand")
							{
								continue;
							}
							num = current2.Key == "head";
						}
						else
						{
							num = current2.Key == "body";
						}
						if (!num)
						{
							throw new MinecraftCommandException("Equipment slot '" + current2.Key + "' is not implemented for '" + id + "'");
						}
					}
				}
				return true;
			}
			if (id == "minecraft:painting")
			{
				if (key == "facing")
				{
					RequireMobInt(key, raw, 0, 3);
					return true;
				}
				if (key == "variant")
				{
					string variant = MinecraftItemRegistry.NormalizeId(MinecraftCommandReader.Unquote(raw));
					if (!MinecraftPaintings.Variants.Any((MinecraftPaintings.Variant v) => v.id == variant))
					{
						throw new MinecraftCommandException("Unknown painting variant '" + variant + "'");
					}
					return true;
				}
			}
			if (id == "minecraft:shulker")
			{
				switch (key)
				{
				case "Color":
					RequireMobInt(key, raw, 0, 16);
					return true;
				case "AttachFace":
					RequireMobInt(key, raw, 0, 5);
					return true;
				case "Peek":
					RequireMobInt(key, raw, 0, 100);
					return true;
				}
			}
			if (key == "AgeLocked" && MinecraftEntityWorld.CanBeBaby(id))
			{
				RequireMobBool(key, raw);
				return true;
			}
			if (MinecraftEntityWorld.IsPiglinFamily(id))
			{
				switch (key)
				{
				case "IsImmuneToZombification":
					RequireMobBool(key, raw);
					return true;
				case "TimeInOverworld":
				case "AngerTime":
					RequireMobInt(key, raw, 0, int.MaxValue);
					return true;
				}
			}
			if (MinecraftEntityWorld.IsRideableAnimal(id))
			{
				switch (key)
				{
				case "Tame":
				case "Saddle":
				case "ChestedHorse":
					RequireMobBool(key, raw);
					return true;
				case "Temper":
					RequireMobInt(key, raw, 0, 100);
					return true;
				case "LastPoseTick":
					RequireMobLong(key, raw);
					return true;
				}
				if (id == "minecraft:horse" && key == "Variant")
				{
					RequireMobInt(key, raw, 0, 1030);
					return true;
				}
			}
			if (MinecraftEntityWorld.IsAmphibian(id))
			{
				if (key == "AgeLocked" || key == "FromBucket" || (id == "minecraft:turtle" && key == "HasEgg"))
				{
					RequireMobBool(key, raw);
					return true;
				}
				if (id == "minecraft:tadpole" && key == "Age")
				{
					RequireMobInt(key, raw, 0, int.MaxValue);
					return true;
				}
				if (id == "minecraft:axolotl" && key == "Variant")
				{
					RequireMobInt(key, raw, 0, 4);
					return true;
				}
				if (id == "minecraft:frog" && key == "variant")
				{
					MobVariant(raw, "temperate", "warm", "cold");
					return true;
				}
			}
			if (id == "minecraft:zombie_nautilus" && key == "variant")
			{
				MobVariant(raw, "temperate", "warm");
				return true;
			}
			bool flag = id == "minecraft:wolf" || id == "minecraft:cat";
			if (flag && (key == "variant" || key == "sound_variant"))
			{
				MinecraftCompanionData.Validate(id.Substring(10), MinecraftCommandReader.Unquote(raw), key == "sound_variant");
				return true;
			}
			if (flag && key == "Owner")
			{
				ReadMobOwner(raw);
				return true;
			}
			if ((flag && key == "Sitting") || (id == "minecraft:ocelot" && key == "Trusting"))
			{
				RequireMobBool(key, raw);
				return true;
			}
			if (flag && key == "CollarColor")
			{
				RequireMobInt(key, raw, 0, 15);
				return true;
			}
			if (id == "minecraft:rabbit" && key == "RabbitType")
			{
				int num2 = RequireMobInt(key, raw, 0, 99);
				if (num2 > 5 && num2 != 99)
				{
					throw new MinecraftCommandException("RabbitType must be 0–5 or 99");
				}
				return true;
			}
			if (id == "minecraft:hoglin")
			{
				switch (key)
				{
				case "IsImmuneToZombification":
				case "CannotBeHunted":
					RequireMobBool(key, raw);
					return true;
				case "TimeInOverworld":
					RequireMobInt(key, raw, 0, int.MaxValue);
					return true;
				}
			}
			if (MinecraftEntityWorld.IsFish(id) && key == "FromBucket")
			{
				RequireMobBool(key, raw);
				return true;
			}
			if (id == "minecraft:pufferfish" && key == "PuffState")
			{
				RequireMobInt(key, raw, 0, 2);
				return true;
			}
			if (id == "minecraft:tropical_fish" && key == "Variant")
			{
				RequireMobInt(key, raw, int.MinValue, int.MaxValue);
				return true;
			}
			if (id == "minecraft:salmon" && key == "type")
			{
				string text = MinecraftCommandReader.Unquote(raw);
				if (text != "small" && text != "medium" && text != "large")
				{
					throw new MinecraftCommandException("Unknown salmon size '" + text + "'");
				}
				return true;
			}
			return false;
		}
		}
	}

	private static int MobVariant(string raw, params string[] ids)
	{
		string text = MinecraftCommandReader.Unquote(raw).Replace("minecraft:", "");
		int num = Array.IndexOf(ids, text);
		if (num < 0)
		{
			throw new MinecraftCommandException("Unknown variant '" + text + "'");
		}
		return num;
	}

	private static Vector3Int MobBlockPos(string raw)
	{
		raw = raw.Trim();
		if (raw.Length < 2 || raw[0] != '[' || raw[raw.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Expected a three-integer block position");
		}
		string text = raw.Substring(1, raw.Length - 2);
		if (text.StartsWith("I;", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		List<string> list = MinecraftCommandReader.SplitTopLevel(text, ',');
		if (list.Count != 3)
		{
			throw new MinecraftCommandException("Expected a three-integer block position");
		}
		return new Vector3Int(RequireMobInt("x", list[0], int.MinValue, int.MaxValue), RequireMobInt("y", list[1], int.MinValue, int.MaxValue), RequireMobInt("z", list[2], int.MinValue, int.MaxValue));
	}

	private static long RequireMobLong(string key, string raw)
	{
		if (!long.TryParse(raw.TrimEnd('L', 'l'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			throw new MinecraftCommandException("Expected long " + key);
		}
		return result;
	}

	private static void RequireMobBool(string key, string raw)
	{
		if (raw != "true" && raw != "false" && !TrySnbtInt(raw, out var _))
		{
			throw new MinecraftCommandException("Expected boolean " + key);
		}
	}

	private static int RequireMobInt(string key, string raw, int minimum, int maximum)
	{
		if (!TrySnbtInt(raw, out var value) || value < minimum || value > maximum)
		{
			throw new MinecraftCommandException(key + " must be between " + minimum + " and " + maximum);
		}
		return value;
	}

	private static string ReadMobOwner(string raw)
	{
		if (Guid.TryParse(MinecraftCommandReader.Unquote(raw), out var result))
		{
			return result.ToString();
		}
		if (raw.StartsWith("[I;", StringComparison.OrdinalIgnoreCase) && raw.EndsWith("]", StringComparison.Ordinal))
		{
			string[] array = raw.Substring(3, raw.Length - 4).Split(',');
			if (array.Length == 4)
			{
				string text = "";
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					text += ((uint)RequireMobInt("Owner", text2.Trim(), int.MinValue, int.MaxValue)).ToString("x8", CultureInfo.InvariantCulture);
				}
				return Guid.ParseExact(text, "N").ToString();
			}
		}
		throw new MinecraftCommandException("Owner must be a UUID or four-integer UUID array");
	}

	private void ValidateMobOwnerBeforeSpawn(Dictionary<string, string> nbt)
	{
		if (nbt != null && nbt.TryGetValue("Owner", out var value))
		{
			string uuid = new MinecraftCommandTarget
			{
				player = Manager
			}.Tags.Uuid;
			if (!string.Equals(ReadMobOwner(value), uuid, StringComparison.OrdinalIgnoreCase))
			{
				throw new MinecraftCommandException("Only the player loaded in this school can own a summoned pet");
			}
		}
	}

	private void ConfigureMobData(MinecraftEntityWorld world, MinecraftEntityWorld.Actor a, Dictionary<string, string> data)
	{
		if (data.TryGetValue("CustomName", out var value))
		{
			a.health.SetCustomName(TextComponent(value));
		}
		if (data.TryGetValue("CustomNameVisible", out value))
		{
			a.health.SetCustomName(a.health.CustomName, SummonBool(value));
		}
		if (data.TryGetValue("PersistenceRequired", out value))
		{
			a.health.PersistenceRequired = SummonBool(value);
		}
		string id = a.definition.id;
		if (id == "minecraft:creaking" && data.TryGetValue("home_pos", out value))
		{
			a.CreakingHome = MobBlockPos(value);
		}
		int value5;
		int? num;
		if (id == "minecraft:villager" || id == "minecraft:zombie_villager")
		{
			if (data.TryGetValue("VillagerData", out value))
			{
				Dictionary<string, string> dictionary = ComponentMap(value);
				if (dictionary.TryGetValue("type", out var value2))
				{
					a.VillagerType = VillagerTypes[MobVariant(value2, VillagerTypes)];
				}
				if (dictionary.TryGetValue("profession", out var value3))
				{
					a.VillagerProfession = VillagerProfessions[MobVariant(value3, VillagerProfessions)];
				}
				if (dictionary.TryGetValue("level", out var value4) && TrySnbtInt(value4, out value5))
				{
					a.VillagerLevel = value5;
				}
			}
			string villagerProfession = a.VillagerProfession;
			string villagerType = a.VillagerType;
			int? level = a.VillagerLevel;
			num = null;
			world.SetVillagerData(a, villagerProfession, villagerType, level, null, null, num);
			if (data.TryGetValue("Xp", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetVillagerData(a, null, null, null, num);
			}
			if (data.TryGetValue("FoodLevel", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetVillagerData(a, null, null, null, null, num);
			}
			if (data.TryGetValue("RestocksToday", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetVillagerData(a, null, null, null, null, null, num);
			}
			if (data.TryGetValue("LastRestock", out value))
			{
				long? lastRestock = RequireMobLong("LastRestock", value);
				num = null;
				world.SetVillagerData(a, null, null, null, null, null, num, lastRestock);
			}
		}
		if (id == "minecraft:copper_golem")
		{
			if (data.TryGetValue("weather_state", out value))
			{
				world.SetCopperGolemData(a, MobVariant(value, "unaffected", "exposed", "weathered", "oxidized"));
			}
			if (data.TryGetValue("next_weather_age", out value))
			{
				long? lastRestock = RequireMobLong("next_weather_age", value);
				num = null;
				world.SetCopperGolemData(a, num, lastRestock);
			}
		}
		if (id == "minecraft:sulfur_cube")
		{
			if (data.TryGetValue("from_bucket", out value))
			{
				bool? flag = SummonBool(value);
				bool? fromBucket = flag;
				num = null;
				world.SetSulfurCubeData(a, null, null, fromBucket, num);
			}
			if (data.TryGetValue("pickup_timer", out value) && TrySnbtInt(value, out value5))
			{
				int? pickupTimer = value5;
				num = null;
				world.SetSulfurCubeData(a, null, pickupTimer, null, num);
			}
			if (data.TryGetValue("fuse", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetSulfurCubeData(a, null, null, null, num);
			}
		}
		if (MinecraftEntityWorld.IsUtilityMob(id) && data.TryGetValue("equipment", out value))
		{
			foreach (KeyValuePair<string, string> item in ComponentMap(value))
			{
				MinecraftItemStack minecraftItemStack = MinecraftContainerContents.DecodeItem(item.Value);
				if (id == "minecraft:sulfur_cube")
				{
					num = null;
					int? pickupTimer2 = num;
					num = null;
					world.SetSulfurCubeData(a, minecraftItemStack, pickupTimer2, null, num);
				}
				else if (item.Key == "mainhand")
				{
					MinecraftItemStack carried = minecraftItemStack;
					num = null;
					world.SetCopperGolemData(a, num, null, carried);
				}
				else if (item.Key == "head")
				{
					MinecraftItemStack carried = minecraftItemStack;
					num = null;
					world.SetCopperGolemData(a, num, null, null, carried);
				}
			}
		}
		if (id == "minecraft:shulker")
		{
			if (data.TryGetValue("Color", out value) && TrySnbtInt(value, out value5))
			{
				a.ShulkerColor = value5;
			}
			if (data.TryGetValue("AttachFace", out value) && TrySnbtInt(value, out value5))
			{
				a.ShulkerAttachFace = value5;
			}
			if (data.TryGetValue("Peek", out value) && TrySnbtInt(value, out value5))
			{
				a.ShulkerPeek = value5;
			}
		}
		if (data.TryGetValue("AgeLocked", out value))
		{
			a.ageLocked = SummonBool(value);
		}
		if (MinecraftEntityWorld.IsPiglinFamily(id))
		{
			if (data.TryGetValue("IsImmuneToZombification", out value))
			{
				a.PiglinImmuneToZombification = SummonBool(value);
			}
			if (data.TryGetValue("TimeInOverworld", out value) && TrySnbtInt(value, out value5))
			{
				a.PiglinTimeInOverworld = value5;
			}
			if (data.TryGetValue("AngerTime", out value) && TrySnbtInt(value, out value5))
			{
				a.PiglinAngerTicks = value5;
			}
		}
		if (MinecraftEntityWorld.IsRideableAnimal(id))
		{
			if (data.TryGetValue("Tame", out value))
			{
				bool? tamed = SummonBool(value);
				num = null;
				world.SetMountData(a, tamed, null, null, null, num);
			}
			if (data.TryGetValue("Saddle", out value))
			{
				bool? flag = SummonBool(value);
				bool? saddle = flag;
				num = null;
				world.SetMountData(a, null, saddle, null, null, num);
			}
			if (data.TryGetValue("ChestedHorse", out value))
			{
				bool? flag = SummonBool(value);
				bool? chest = flag;
				num = null;
				world.SetMountData(a, null, null, chest, null, num);
			}
			if (data.TryGetValue("Temper", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetMountData(a, null, null, null, num);
			}
			if (id == "minecraft:horse" && data.TryGetValue("Variant", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetMountData(a, null, null, null, null, num);
			}
			if (data.TryGetValue("LastPoseTick", out value))
			{
				long? lastRestock = RequireMobLong("LastPoseTick", value);
				num = null;
				world.SetMountData(a, null, null, null, null, num, lastRestock);
			}
		}
		if (MinecraftEntityWorld.IsAmphibian(id))
		{
			if (data.TryGetValue("AgeLocked", out value))
			{
				bool? flag = SummonBool(value);
				num = null;
				world.SetAmphibianData(a, null, num, flag);
			}
			if (data.TryGetValue("HasEgg", out value))
			{
				bool? flag = SummonBool(value);
				num = null;
				world.SetAmphibianData(a, null, num, null, flag);
			}
			if (id == "minecraft:tadpole" && data.TryGetValue("Age", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetAmphibianData(a, null, num);
			}
			if (id == "minecraft:axolotl" && data.TryGetValue("Variant", out value) && TrySnbtInt(value, out value5))
			{
				int? variant = value5;
				num = null;
				world.SetAmphibianData(a, variant, num);
			}
			if (id == "minecraft:frog" && data.TryGetValue("variant", out value))
			{
				int? variant2 = MobVariant(value, "temperate", "warm", "cold");
				num = null;
				world.SetAmphibianData(a, variant2, num);
			}
		}
		if (id == "minecraft:zombie_nautilus" && data.TryGetValue("variant", out value))
		{
			world.SetNautilusVariant(a, MinecraftCommandReader.Unquote(value).Replace("minecraft:", ""));
		}
		if (id == "minecraft:wolf" || id == "minecraft:cat")
		{
			if (data.TryGetValue("variant", out value))
			{
				string variant3 = MinecraftCommandReader.Unquote(value);
				num = null;
				world.SetCompanionData(a, variant3, null, null, null, null, num);
			}
			if (data.TryGetValue("sound_variant", out value))
			{
				string soundVariant = MinecraftCommandReader.Unquote(value);
				num = null;
				world.SetCompanionData(a, null, soundVariant, null, null, null, num);
			}
			if (data.ContainsKey("Owner"))
			{
				bool? tamed2 = true;
				num = null;
				world.SetCompanionData(a, null, null, tamed2, null, null, num);
			}
			if (data.TryGetValue("Sitting", out value))
			{
				bool? flag = SummonBool(value);
				bool? sitting = flag;
				num = null;
				world.SetCompanionData(a, null, null, null, sitting, null, num);
			}
			if (data.TryGetValue("CollarColor", out value) && TrySnbtInt(value, out value5))
			{
				num = value5;
				world.SetCompanionData(a, null, null, null, null, num);
			}
		}
		if (data.TryGetValue("RabbitType", out value) && TrySnbtInt(value, out value5))
		{
			num = value5;
			world.SetCompanionData(a, null, null, null, null, null, num);
		}
		if (data.TryGetValue("Trusting", out value))
		{
			bool? flag = SummonBool(value);
			num = null;
			world.SetCompanionData(a, null, null, null, null, null, num, flag);
		}
		if (data.TryGetValue("IsImmuneToZombification", out value))
		{
			bool? immuneToZombification = SummonBool(value);
			num = null;
			world.SetHoglinData(a, immuneToZombification, null, num);
		}
		if (data.TryGetValue("CannotBeHunted", out value))
		{
			bool? flag = SummonBool(value);
			bool? cannotBeHunted = flag;
			num = null;
			world.SetHoglinData(a, null, cannotBeHunted, num);
		}
		if (data.TryGetValue("TimeInOverworld", out value) && TrySnbtInt(value, out value5))
		{
			num = value5;
			world.SetHoglinData(a, null, null, num);
		}
		if (id == "minecraft:tropical_fish" && data.TryGetValue("Variant", out value) && TrySnbtInt(value, out value5))
		{
			int? variant4 = value5;
			num = null;
			world.SetAquaticData(a, variant4, null, num);
		}
		if (data.TryGetValue("FromBucket", out value))
		{
			bool? flag = SummonBool(value);
			num = null;
			world.SetAquaticData(a, null, null, num, flag);
		}
		if (data.TryGetValue("PuffState", out value) && TrySnbtInt(value, out value5))
		{
			num = value5;
			world.SetAquaticData(a, null, null, num);
		}
		if (id == "minecraft:salmon" && data.TryGetValue("type", out value))
		{
			num = Array.IndexOf(new string[3] { "small", "medium", "large" }, MinecraftCommandReader.Unquote(value));
			world.SetAquaticData(a, null, num);
		}
		ConfigureCommonMobNbt(world, a, data);
	}

	private static List<string> NbtList(string raw)
	{
		raw = raw.Trim();
		if (raw.Length < 2 || raw[0] != '[' || raw[raw.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Expected a list");
		}
		return (from s in MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ',')
			where !string.IsNullOrWhiteSpace(s)
			select s).ToList();
	}

	private static float MobFloat(string key, string raw)
	{
		if (!float.TryParse(raw.Trim().TrimEnd('f', 'F', 'd', 'D'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result))
		{
			throw new MinecraftCommandException("Expected finite number " + key);
		}
		return result;
	}

	private static bool Merchant(string id)
	{
		if (!(id == "minecraft:villager") && !(id == "minecraft:wandering_trader"))
		{
			return id == "minecraft:zombie_villager";
		}
		return true;
	}

	private static bool ValidateCommonMobNbt(string id, string key, string raw)
	{
		if (key == "Offers" && Merchant(id))
		{
			ReadOffers(raw);
			return true;
		}
		bool flag = MinecraftEntityWorld.GetDefinition(id) != null || MinecraftEntityWorld.SchoolIds.Contains(id);
		if (flag && (key == "NoAI" || key == "Invulnerable"))
		{
			RequireMobBool(key, raw);
			return true;
		}
		if (flag && key == "Health")
		{
			MobFloat(key, raw);
			return true;
		}
		if (flag && key == "Fire")
		{
			RequireMobInt(key, raw, -32768, 32767);
			return true;
		}
		if (key == "Rotation")
		{
			List<string> list = NbtList(raw);
			if (list.Count != 2)
			{
				throw new MinecraftCommandException("Rotation needs yaw and pitch");
			}
			foreach (string item in list)
			{
				MobFloat(key, item);
			}
			return true;
		}
		if (key == "Tags")
		{
			List<string> list2 = NbtList(raw);
			if (list2.Count > 1024)
			{
				throw new MinecraftCommandException("Too many entity tags");
			}
			foreach (string item2 in list2)
			{
				SnbtString(item2);
			}
			return true;
		}
		if (id == "minecraft:end_crystal")
		{
			switch (key)
			{
			case "ShowBottom":
			case "Invulnerable":
				RequireMobBool(key, raw);
				return true;
			case "beam_target":
				MobBlockPos(raw);
				return true;
			}
		}
		if (id == "minecraft:cushion" && key == "color")
		{
			MinecraftBanner.ParseColor(raw);
			return true;
		}
		if (id == "minecraft:item_frame" || id == "minecraft:glow_item_frame")
		{
			switch (key)
			{
			case "Facing":
				RequireMobInt(key, raw, 0, 5);
				return true;
			case "ItemRotation":
				RequireMobInt(key, raw, 0, 7);
				return true;
			case "Invisible":
			case "Fixed":
				RequireMobBool(key, raw);
				return true;
			case "Item":
				MinecraftContainerContents.DecodeItem(raw);
				return true;
			}
		}
		return false;
	}

	private static int OfferInt(Dictionary<string, string> values, string key, int fallback)
	{
		if (!values.TryGetValue(key, out var value))
		{
			return fallback;
		}
		return RequireMobInt(key, value, int.MinValue, int.MaxValue);
	}

	private static List<MinecraftPassiveMobMenu.Offer> ReadOffers(string raw)
	{
		Dictionary<string, string> dictionary = ComponentMap(raw);
		List<MinecraftPassiveMobMenu.Offer> list = new List<MinecraftPassiveMobMenu.Offer>();
		if (!dictionary.TryGetValue("Recipes", out var value))
		{
			return list;
		}
		foreach (string item in NbtList(value))
		{
			Dictionary<string, string> dictionary2 = ComponentMap(item);
			if (!dictionary2.TryGetValue("buy", out var value2) || !dictionary2.TryGetValue("sell", out var value3))
			{
				throw new MinecraftCommandException("Trade needs buy and sell items");
			}
			MinecraftItemStack minecraftItemStack = ReadTradeItem(value2);
			MinecraftItemStack result = ReadTradeItem(value3);
			string value4;
			string value5;
			MinecraftPassiveMobMenu.Offer offer = new MinecraftPassiveMobMenu.Offer
			{
				cost = minecraftItemStack,
				result = result,
				baseCost = minecraftItemStack.count,
				costB = (dictionary2.TryGetValue("buyB", out value4) ? ReadTradeItem(value4) : new MinecraftItemStack()),
				uses = OfferInt(dictionary2, "uses", 0),
				maxUses = OfferInt(dictionary2, "maxUses", 4),
				xp = OfferInt(dictionary2, "xp", 1),
				specialPriceDiff = OfferInt(dictionary2, "specialPrice", 0),
				demand = OfferInt(dictionary2, "demand", 0),
				priceMultiplier = (dictionary2.TryGetValue("priceMultiplier", out value5) ? MobFloat("priceMultiplier", value5) : 0f)
			};
			if (dictionary2.TryGetValue("rewardExp", out var value6))
			{
				RequireMobBool("rewardExp", value6);
				offer.rewardExp = SummonBool(value6);
			}
			offer.loadedSpecialPrice = offer.specialPriceDiff;
			offer.cost.count = Mathf.Clamp(offer.baseCost + Math.Max(0, Mathf.FloorToInt((float)(offer.baseCost * offer.demand) * offer.priceMultiplier)) + offer.specialPriceDiff, 1, offer.cost.MaxStack);
			list.Add(offer);
		}
		return list;
	}

	private static MinecraftItemStack ReadTradeItem(string raw)
	{
		Dictionary<string, string> dictionary = ComponentMap(raw);
		if (dictionary.TryGetValue("count", out var value))
		{
			dictionary["count"] = RequireMobInt("count", value, 1, 99).ToString(CultureInfo.InvariantCulture);
		}
		return MinecraftContainerContents.DecodeItem("{" + string.Join(",", dictionary.Select((KeyValuePair<string, string> p) => MinecraftContainerContents.Quote(p.Key) + ":" + p.Value)) + "}");
	}

	private void ConfigureCommonMobNbt(MinecraftEntityWorld world, MinecraftEntityWorld.Actor a, Dictionary<string, string> data)
	{
		if (data.TryGetValue("NoAI", out var value))
		{
			a.CommandNoAI = SummonBool(value);
		}
		if (data.TryGetValue("Invulnerable", out value))
		{
			a.health.CommandInvulnerable = SummonBool(value);
		}
		if (data.TryGetValue("Health", out value))
		{
			a.health.SetCommandHealth(MobFloat("Health", value));
		}
		if (data.TryGetValue("Fire", out value))
		{
			a.health.SetCommandFire(RequireMobInt("Fire", value, -32768, 32767));
		}
		if (data.TryGetValue("Offers", out value) && Merchant(a.definition.id))
		{
			a.traderOffers = ReadOffers(value);
			a.villagerOffersLevel = a.VillagerLevel;
		}
	}

	private void ConfigureCommonEntityNbt(GameObject entity, Dictionary<string, string> data)
	{
		if (entity == null || data == null)
		{
			return;
		}
		if (data.TryGetValue("Tags", out var value))
		{
			MinecraftEntityCommandTags minecraftEntityCommandTags = entity.GetComponent<MinecraftEntityCommandTags>();
			if (minecraftEntityCommandTags == null)
			{
				minecraftEntityCommandTags = entity.AddComponent<MinecraftEntityCommandTags>();
			}
			foreach (string item in NbtList(value))
			{
				minecraftEntityCommandTags.Tags.Add(SnbtString(item));
			}
		}
		if (data.TryGetValue("Rotation", out value))
		{
			List<string> list = NbtList(value);
			float num = MobFloat("yaw", list[0]);
			float value2 = MobFloat("pitch", list[1]);
			MinecraftNpcHealth component = entity.GetComponent<MinecraftNpcHealth>();
			MinecraftEntityWorld.Actor actor = ((component != null) ? Manager.GetComponent<MinecraftEntityWorld>().FindActor(component) : null);
			entity.transform.rotation = Quaternion.Euler(0f, 0f - num, 0f);
			if (actor != null)
			{
				actor.CommandPitch = Mathf.Clamp(value2, -90f, 90f);
				actor.rotationPrevious = (actor.rotationCurrent = entity.transform.rotation);
			}
		}
	}

	private static void ValidateFireworks(string raw)
	{
		Dictionary<string, string> dictionary = ComponentMap(raw);
		if (dictionary.TryGetValue("flight_duration", out var value) && (!TrySnbtInt(value, out var value2) || value2 < 0 || value2 > 255))
		{
			throw new MinecraftCommandException("Firework flight_duration must be between 0 and 255");
		}
		if (!dictionary.TryGetValue("explosions", out var value3))
		{
			return;
		}
		if (!value3.StartsWith("[") || !value3.EndsWith("]"))
		{
			throw new MinecraftCommandException("Expected a firework explosions list");
		}
		string[] array = (from v in MinecraftCommandReader.SplitTopLevel(value3.Substring(1, value3.Length - 2), ',')
			where !string.IsNullOrWhiteSpace(v)
			select v).ToArray();
		if (array.Length > 256)
		{
			throw new MinecraftCommandException("A firework may have at most 256 explosions");
		}
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Dictionary<string, string> dictionary2 = ComponentMap(array2[i]);
			if (!dictionary2.TryGetValue("shape", out var value4) || !new string[5] { "small_ball", "large_ball", "star", "creeper", "burst" }.Contains(MinecraftCommandReader.Unquote(value4)))
			{
				throw new MinecraftCommandException("Expected a firework shape: small_ball, large_ball, star, creeper or burst");
			}
			string[] array3 = new string[2] { "colors", "fade_colors" };
			foreach (string key in array3)
			{
				if (!dictionary2.TryGetValue(key, out var value5))
				{
					continue;
				}
				if (!value5.StartsWith("[") || !value5.EndsWith("]"))
				{
					throw new MinecraftCommandException("Expected an integer color list");
				}
				value5 = value5.Substring(1, value5.Length - 2);
				if (value5.StartsWith("I;", StringComparison.OrdinalIgnoreCase))
				{
					value5 = value5.Substring(2);
				}
				foreach (string item in MinecraftCommandReader.SplitTopLevel(value5, ','))
				{
					if (!string.IsNullOrWhiteSpace(item) && !TrySnbtInt(item, out var _))
					{
						throw new MinecraftCommandException("Expected an integer firework color");
					}
				}
			}
			array3 = new string[2] { "has_trail", "has_twinkle" };
			foreach (string text in array3)
			{
				if (dictionary2.TryGetValue(text, out var value7) && value7 != "true" && value7 != "false" && value7 != "1b" && value7 != "0b")
				{
					throw new MinecraftCommandException("Expected a boolean for " + text);
				}
			}
		}
	}

	private static void ValidatePotionDurationScale(string raw)
	{
		if (!float.TryParse(raw.TrimEnd('f', 'F', 'd', 'D'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsInfinity(result) || float.IsNaN(result) || result < 0f)
		{
			throw new MinecraftCommandException("Expected a nonnegative potion duration scale");
		}
	}

	private MinecraftCommandResult Ride(MinecraftCommandReader r)
	{
		MinecraftCommandTarget minecraftCommandTarget = Select(r, players: false, single: true).Single();
		string text = r.String();
		MinecraftEntityWorld component = Manager.GetComponent<MinecraftEntityWorld>();
		MinecraftBoats component2 = Manager.GetComponent<MinecraftBoats>();
		MinecraftRails component3 = Manager.GetComponent<MinecraftRails>();
		MinecraftCushions component4 = Manager.GetComponent<MinecraftCushions>();
		bool num;
		if (text == "dismount")
		{
			r.End();
			if (!minecraftCommandTarget.IsPlayer)
			{
				if (minecraftCommandTarget.npc != null)
				{
					num = minecraftCommandTarget.npc.IsMounted;
					goto IL_00be;
				}
			}
			else
			{
				if (component.IsRidingAnimal || component.IsRidingHappyGhast || component.IsRidingLlama || component2.IsRiding || component3.IsRiding)
				{
					goto IL_00d7;
				}
				if ((object)component4 != null)
				{
					num = component4.IsRiding;
					goto IL_00be;
				}
			}
			goto IL_00c0;
		}
		if (text != "mount")
		{
			throw new MinecraftCommandException("Expected mount or dismount");
		}
		MinecraftCommandTarget minecraftCommandTarget2 = Select(r, players: false, single: true).Single();
		r.End();
		if (minecraftCommandTarget.Transform == minecraftCommandTarget2.Transform)
		{
			throw new MinecraftCommandException("An entity cannot ride itself");
		}
		if (minecraftCommandTarget.EntityId == "minecraft:warden" || MinecraftEntityWorld.IsBoss(minecraftCommandTarget.EntityId))
		{
			throw new MinecraftCommandException("This entity cannot ride another entity");
		}
		bool flag = false;
		if (minecraftCommandTarget2.npc != null)
		{
			MinecraftEntityWorld.Actor actor = component.FindActor(minecraftCommandTarget2.npc);
			if (actor != null && MinecraftEntityWorld.IsRideableAnimal(actor.definition.id))
			{
				flag = (minecraftCommandTarget.IsPlayer ? component.MountAnimal(minecraftCommandTarget2.npc) : (minecraftCommandTarget.npc != null && component.MountAnimalNpc(actor, minecraftCommandTarget.npc)));
			}
			else if (MinecraftEntityWorld.IsHappyGhast(actor))
			{
				flag = (minecraftCommandTarget.IsPlayer ? component.MountHappyGhast(actor) : (minecraftCommandTarget.npc != null && component.MountHappyGhastNpc(actor, minecraftCommandTarget.npc)));
			}
			else if (minecraftCommandTarget.IsPlayer && (actor?.definition.id == "minecraft:llama" || actor?.definition.id == "minecraft:trader_llama"))
			{
				flag = component.MountLlama(minecraftCommandTarget2.npc);
			}
		}
		else if (minecraftCommandTarget2.entity != null)
		{
			MinecraftBoat component5 = minecraftCommandTarget2.Transform.GetComponent<MinecraftBoat>();
			MinecraftMinecart component6 = minecraftCommandTarget2.Transform.GetComponent<MinecraftMinecart>();
			if (component5 != null)
			{
				flag = (minecraftCommandTarget.IsPlayer ? component2.Mount(component5.Data) : (minecraftCommandTarget.npc != null && component2.MountNpc(component5.Data, minecraftCommandTarget.npc)));
			}
			else if (component6 != null && minecraftCommandTarget.IsPlayer)
			{
				flag = component3.Mount(component6.Data);
			}
			else if (minecraftCommandTarget2.EntityId == "minecraft:cushion" && minecraftCommandTarget.IsPlayer)
			{
				flag = component4 != null && component4.MountEntity(minecraftCommandTarget2.Transform.gameObject);
			}
		}
		if (!flag)
		{
			throw new MinecraftCommandException("Cannot mount that entity in its current state");
		}
		return Ok("Made " + minecraftCommandTarget.Name + " ride " + minecraftCommandTarget2.Name);
		IL_00be:
		if (!num)
		{
			goto IL_00c0;
		}
		goto IL_00d7;
		IL_00c0:
		throw new MinecraftCommandException(minecraftCommandTarget.Name + " is not riding anything");
		IL_00d7:
		if (minecraftCommandTarget.IsPlayer)
		{
			component4?.Dismount();
			component.DismountAnimal();
			component.DismountHappyGhast();
			component.DismountLlama();
			component2.Dismount();
			component3.Dismount();
		}
		else
		{
			component.DismountAnimalNpc(minecraftCommandTarget.npc);
			component.DismountHappyGhastNpc(minecraftCommandTarget.npc);
			component2.DismountNpc(minecraftCommandTarget.npc);
		}
		return Ok("Stopped " + minecraftCommandTarget.Name + " from riding");
	}

	public static string SnbtString(string raw, bool mapKey = false)
	{
		if (string.IsNullOrEmpty(raw))
		{
			throw new MinecraftCommandException("Expected string");
		}
		if (raw[0] != '\'' && raw[0] != '"')
		{
			if (!Regex.IsMatch(raw, mapKey ? "^[A-Za-z0-9_.+\\-]+$" : "^[A-Za-z_][A-Za-z0-9_.+\\-]*$") || (!mapKey && (raw.Equals("true", StringComparison.OrdinalIgnoreCase) || raw.Equals("false", StringComparison.OrdinalIgnoreCase))))
			{
				throw new MinecraftCommandException("Expected SNBT string; quote text containing spaces or punctuation");
			}
			return raw;
		}
		char c = raw[0];
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		while (num < raw.Length)
		{
			char c2 = raw[num++];
			if (c2 == c)
			{
				if (num != raw.Length)
				{
					throw new MinecraftCommandException("Unexpected trailing data after quoted string");
				}
				return stringBuilder.ToString();
			}
			if (c2 != '\\')
			{
				stringBuilder.Append(c2);
				continue;
			}
			if (num >= raw.Length)
			{
				throw new MinecraftCommandException("Unclosed quoted string");
			}
			char c3 = raw[num++];
			switch (c3)
			{
			case 'b':
				stringBuilder.Append('\b');
				break;
			case 's':
				stringBuilder.Append(' ');
				break;
			case 't':
				stringBuilder.Append('\t');
				break;
			case 'n':
				stringBuilder.Append('\n');
				break;
			case 'f':
				stringBuilder.Append('\f');
				break;
			case 'r':
				stringBuilder.Append('\r');
				break;
			case '"':
			case '\'':
			case '\\':
				stringBuilder.Append(c3);
				break;
			case 'U':
			case 'u':
			case 'x':
			{
				int num2 = c3 switch
				{
					'u' => 4, 
					'x' => 2, 
					_ => 8, 
				};
				if (num + num2 > raw.Length || !uint.TryParse(raw.Substring(num, num2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result) || result > 1114111)
				{
					throw new MinecraftCommandException("Invalid Unicode escape");
				}
				num += num2;
				if (result <= 65535)
				{
					stringBuilder.Append((char)result);
				}
				else
				{
					stringBuilder.Append(char.ConvertFromUtf32((int)result));
				}
				break;
			}
			case 'N':
				throw new MinecraftCommandException("Named Unicode escapes are unavailable; use a Unicode code point escape");
			default:
				throw new MinecraftCommandException("Invalid escape sequence '\\" + c3 + "'");
			}
		}
		throw new MinecraftCommandException("Unclosed quoted string");
	}

	private static double SummonNumber(string raw)
	{
		raw = raw.Trim();
		if (raw.Length > 0 && "dDfFbBsSlL".IndexOf(raw[raw.Length - 1]) >= 0)
		{
			raw = raw.Substring(0, raw.Length - 1);
		}
		if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || double.IsNaN(result) || double.IsInfinity(result))
		{
			throw new MinecraftCommandException("Expected a finite number");
		}
		return result;
	}

	private static DVec SummonMotion(string raw)
	{
		if (raw.Length < 2 || raw[0] != '[' || raw[raw.Length - 1] != ']')
		{
			throw new MinecraftCommandException("Motion must be a list of three numbers");
		}
		List<string> list = MinecraftCommandReader.SplitTopLevel(raw.Substring(1, raw.Length - 2), ',');
		if (list.Count != 3)
		{
			throw new MinecraftCommandException("Motion must contain exactly three numbers");
		}
		return new DVec(SummonNumber(list[0]), SummonNumber(list[1]), SummonNumber(list[2]));
	}

	private static bool ValidateExtraSummonData(string id, string key, string raw)
	{
		int value2;
		switch (id)
		{
		case "minecraft:fireball":
		case "minecraft:small_fireball":
		case "minecraft:wither_skull":
		case "minecraft:dragon_fireball":
			switch (key)
			{
			case "Motion":
				SummonMotion(raw);
				return true;
			case "acceleration_power":
				SummonNumber(raw);
				return true;
			case "ExplosionPower":
				if (id == "minecraft:fireball")
				{
					if (!TrySnbtInt(raw, out var value) || value < 0 || value > 127)
					{
						throw new MinecraftCommandException("ExplosionPower must be between 0 and 127");
					}
					return true;
				}
				break;
			}
			if (key == "dangerous" && id == "minecraft:wither_skull")
			{
				if (raw != "true" && raw != "false" && !TrySnbtInt(raw, out value2))
				{
					throw new MinecraftCommandException("Expected boolean dangerous");
				}
				return true;
			}
			break;
		}
		if (id == "minecraft:wither" && key == "Invul")
		{
			if (!TrySnbtInt(raw, out var value3) || value3 < 0)
			{
				throw new MinecraftCommandException("Invul must be a nonnegative tick count");
			}
			return true;
		}
		if (id == "minecraft:ender_dragon" && key == "DragonPhase")
		{
			if (!TrySnbtInt(raw, out var value4) || value4 < 0 || value4 > 10)
			{
				throw new MinecraftCommandException("DragonPhase must be between 0 and 10");
			}
			return true;
		}
		if (MinecraftEntityWorld.IsCubeMob(id) && key == "Size")
		{
			if (!TrySnbtInt(raw, out var value5) || value5 < 0 || value5 > 126)
			{
				throw new MinecraftCommandException("Size must be between 0 and 126");
			}
			return true;
		}
		if (id == "minecraft:snow_golem" && key == "Pumpkin")
		{
			if (raw != "true" && raw != "false" && !TrySnbtInt(raw, out value2))
			{
				throw new MinecraftCommandException("Expected boolean Pumpkin");
			}
			return true;
		}
		bool flag = id == "minecraft:llama" || id == "minecraft:trader_llama";
		if (flag)
		{
			switch (key)
			{
			case "Strength":
			case "Variant":
			case "Temper":
				goto IL_0241;
			}
		}
		if (!(id == "minecraft:wandering_trader") || !(key == "DespawnDelay"))
		{
			if (!flag || (!(key == "Tame") && !(key == "ChestedHorse")))
			{
				if (!(id == "minecraft:goat"))
				{
					goto IL_02e8;
				}
				switch (key)
				{
				case "IsScreamingGoat":
				case "HasLeftHorn":
				case "HasRightHorn":
					break;
				default:
					goto IL_02e8;
				}
			}
			if (raw != "true" && raw != "false" && !TrySnbtInt(raw, out value2))
			{
				throw new MinecraftCommandException("Expected boolean " + key);
			}
			return true;
		}
		goto IL_0241;
		IL_0241:
		if (!TrySnbtInt(raw, out value2))
		{
			throw new MinecraftCommandException("Expected integer " + key);
		}
		return true;
		IL_02e8:
		if (id == "minecraft:mooshroom" && key == "Type")
		{
			string text = MinecraftCommandReader.Unquote(raw);
			if (text != "red" && text != "brown")
			{
				throw new MinecraftCommandException("Mooshroom Type must be red or brown");
			}
			return true;
		}
		return false;
	}

	private static bool SummonBool(string raw)
	{
		if (!(raw == "true"))
		{
			if (TrySnbtInt(raw, out var value))
			{
				return value != 0;
			}
			return false;
		}
		return true;
	}

	private void ConfigurePassiveSummon(MinecraftEntityWorld world, MinecraftEntityWorld.Actor actor, Dictionary<string, string> nbt)
	{
		foreach (KeyValuePair<string, string> item in nbt)
		{
			int value;
			switch (item.Key)
			{
			case "Strength":
				if (TrySnbtInt(item.Value, out value))
				{
					world.SetLlamaData(actor, value);
				}
				break;
			case "Variant":
				if (TrySnbtInt(item.Value, out value))
				{
					int? variant = value;
					world.SetLlamaData(actor, null, variant);
				}
				break;
			case "Temper":
				if (TrySnbtInt(item.Value, out value))
				{
					int? variant = value;
					world.SetLlamaData(actor, null, null, null, null, variant);
				}
				break;
			case "Tame":
			{
				bool? rightHorn = SummonBool(item.Value);
				world.SetLlamaData(actor, null, null, rightHorn);
				break;
			}
			case "ChestedHorse":
			{
				bool? rightHorn = SummonBool(item.Value);
				world.SetLlamaData(actor, null, null, null, rightHorn);
				break;
			}
			case "IsScreamingGoat":
				world.SetGoatData(actor, SummonBool(item.Value));
				break;
			case "HasLeftHorn":
			{
				bool? rightHorn = SummonBool(item.Value);
				world.SetGoatData(actor, null, rightHorn);
				break;
			}
			case "HasRightHorn":
			{
				bool? rightHorn = SummonBool(item.Value);
				world.SetGoatData(actor, null, null, rightHorn);
				break;
			}
			case "Type":
				world.SetMooshroomVariant(actor, MinecraftCommandReader.Unquote(item.Value));
				break;
			case "DespawnDelay":
				if (TrySnbtInt(item.Value, out value))
				{
					world.SetTraderDespawn(actor, value);
				}
				break;
			}
		}
	}

	private void ConfigureSummonedProjectile(GameObject entity, Dictionary<string, string> nbt)
	{
		MinecraftLargeFireball component = entity.GetComponent<MinecraftLargeFireball>();
		MinecraftSmallFireball component2 = entity.GetComponent<MinecraftSmallFireball>();
		MinecraftBossProjectile component3 = entity.GetComponent<MinecraftBossProjectile>();
		if (component == null && component2 == null && component3 == null)
		{
			return;
		}
		Vector3 vector = Quaternion.Euler(Source.Pitch, Source.Yaw, 0f) * Vector3.forward;
		DVec motion = new DVec(vector.x, vector.y, vector.z) * 0.1;
		double num = 0.1;
		int? power = null;
		bool? dangerous = null;
		if (nbt != null)
		{
			if (nbt.TryGetValue("Motion", out var value))
			{
				motion = SummonMotion(value);
			}
			if (nbt.TryGetValue("acceleration_power", out value))
			{
				num = SummonNumber(value);
			}
			if (nbt.TryGetValue("ExplosionPower", out value) && TrySnbtInt(value, out var value2))
			{
				power = value2;
			}
			if (nbt.TryGetValue("dangerous", out value))
			{
				dangerous = value == "true" || (TrySnbtInt(value, out var value3) && value3 != 0);
			}
		}
		if (component != null)
		{
			component.ConfigureCommandMotion(motion, num, power);
		}
		else if (component2 != null)
		{
			component2.ConfigureCommandMotion(motion, num);
		}
		else
		{
			component3.ConfigureCommandMotion(motion, num, dangerous);
		}
	}

	public MinecraftCommandResult ValidateCommandSyntax(string input)
	{
		if (Manager == null)
		{
			return new MinecraftCommandResult(success: false, "No command source", 0);
		}
		return new MinecraftCommandDispatcher(Manager, MinecraftCommandSource.Player(Manager), 0, validate: true).Execute(input);
	}

	private void SyntaxTarget(MinecraftCommandReader reader, bool players = false, bool single = false)
	{
		MinecraftCommandTarget.Select(Manager, reader.Read(), players, single, Source, allowEmpty: true);
	}

	private static void OneOf(MinecraftCommandReader reader, params string[] values)
	{
		MinecraftCommandToken minecraftCommandToken = reader.Read();
		if (!values.Contains(minecraftCommandToken.text))
		{
			throw new MinecraftCommandException("Incorrect argument for command", minecraftCommandToken.start);
		}
	}

	private string SyntaxId(MinecraftCommandReader reader, Func<string, bool> exists, string registry)
	{
		MinecraftCommandToken minecraftCommandToken = reader.Read();
		string text = MinecraftCommandReader.NormalizeId(minecraftCommandToken.text);
		if (!exists(text))
		{
			throw new MinecraftCommandException("Can't find element '" + text + "' of type 'minecraft:" + registry + "'", minecraftCommandToken.start);
		}
		return text;
	}

	private MinecraftCommandResult ValidateSyntax(string command, MinecraftCommandReader r)
	{
		switch (command)
		{
		case "execute":
			return ExecuteContext(r);
		case "summon":
		{
			string id3 = SummonType(r.Read());
			if (r.Has)
			{
				ReadCoordinates(r, 3);
			}
			SummonNbt(r, id3);
			break;
		}
		case "ride":
		{
			SyntaxTarget(r, players: false, single: true);
			string peek6 = r.Peek;
			OneOf(r, "mount", "dismount");
			if (peek6 == "mount")
			{
				SyntaxTarget(r, players: false, single: true);
			}
			break;
		}
		case "fill":
			ReadFill(r);
			break;
		case "gamemode":
			OneOf(r, "survival", "creative", "adventure", "spectator");
			if (r.Has)
			{
				SyntaxTarget(r, players: true);
			}
			break;
		case "give":
			SyntaxTarget(r, players: true);
			ParseItem(r.Read());
			if (r.Has)
			{
				r.Int(1);
			}
			break;
		case "clear":
			if (r.Has)
			{
				SyntaxTarget(r, players: true);
			}
			if (r.Has)
			{
				MinecraftCommandToken token = r.Read();
				if (token.text.StartsWith("#"))
				{
					string id2 = MinecraftCommandReader.NormalizeId(token.text.Substring(1));
					if (!MinecraftCommandRegistry.ItemTags.Any((MinecraftCommandRegistry.Tag t) => t.id == id2))
					{
						throw new MinecraftCommandException("Unknown item tag '" + id2 + "'", token.start);
					}
				}
				else if (token.text != "*")
				{
					ParseItem(token);
				}
			}
			if (r.Has)
			{
				r.Int(0);
			}
			break;
		case "item":
			OneOf(r, "replace", "fill", "override");
			r.Literal("entity");
			SyntaxTarget(r, players: true);
			SyntaxSlots(r);
			if (r.Peek == "with")
			{
				r.Read();
				ParseItem(r.Read());
				if (r.Has)
				{
					r.Int(1, 99);
				}
			}
			else
			{
				r.Literal("from");
				r.Literal("entity");
				SyntaxTarget(r, players: false, single: true);
				SyntaxSlots(r);
			}
			break;
		case "effect":
		{
			string peek7 = r.Peek;
			OneOf(r, "give", "clear");
			if (peek7 == "give")
			{
				SyntaxTarget(r);
				SyntaxId(r, MinecraftPlayerEffects.IsValid, "mob_effect");
				if (r.Has)
				{
					if (r.Peek == "infinite")
					{
						r.Read();
					}
					else
					{
						r.Int(1, 1000000);
					}
				}
				if (r.Has)
				{
					r.Int(0, 255);
				}
				if (r.Has)
				{
					r.Bool();
				}
			}
			else
			{
				if (r.Has)
				{
					SyntaxTarget(r);
				}
				if (r.Has)
				{
					SyntaxId(r, MinecraftPlayerEffects.IsValid, "mob_effect");
				}
			}
			break;
		}
		case "enchant":
			SyntaxTarget(r);
			SyntaxId(r, (string id) => MinecraftCommandRegistry.GetEnchantment(id) != null, "enchantment");
			if (r.Has)
			{
				r.Int(0);
			}
			break;
		case "attribute":
		{
			SyntaxTarget(r, players: false, single: true);
			SyntaxId(r, (string id) => id.StartsWith("minecraft:") && MinecraftCommandAttributes.Ids.Contains(id.Substring(10)), "attribute");
			string peek2 = r.Peek;
			OneOf(r, "get", "base", "modifier");
			if (peek2 == "get")
			{
				if (r.Has)
				{
					r.Double();
				}
				break;
			}
			if (peek2 == "base")
			{
				string peek3 = r.Peek;
				OneOf(r, "get", "set", "reset");
				if (peek3 == "set")
				{
					r.Double();
				}
				else if (peek3 == "get" && r.Has)
				{
					r.Double();
				}
				break;
			}
			string peek4 = r.Peek;
			OneOf(r, "add", "remove", "value");
			if (peek4 == "value")
			{
				r.Literal("get");
			}
			MinecraftCommandReader.NormalizeId(r.String());
			if (peek4 == "add")
			{
				r.Double();
				OneOf(r, "add_value", "add_multiplied_base", "add_multiplied_total");
			}
			else if (peek4 == "value" && r.Has)
			{
				r.Double();
			}
			break;
		}
		case "damage":
			SyntaxTarget(r, players: false, single: true);
			r.Double(0.0, 3.4028234663852886E+38);
			if (r.Has)
			{
				SyntaxId(r, (string id) => MinecraftCommandRegistry.DamageTypes.Contains(id), "damage_type");
			}
			if (!r.Has)
			{
				break;
			}
			if (r.Peek == "at")
			{
				r.Read();
				ReadCoordinates(r, 3);
				break;
			}
			r.Literal("by");
			SyntaxTarget(r, players: false, single: true);
			if (r.Has)
			{
				r.Literal("from");
				SyntaxTarget(r, players: false, single: true);
			}
			break;
		case "kill":
			if (r.Has)
			{
				SyntaxTarget(r);
			}
			break;
		case "tp":
		case "teleport":
			if (!r.Has)
			{
				r.Read();
			}
			if (!CoordinateToken(r.Peek))
			{
				SyntaxTarget(r);
				if (!r.Has)
				{
					break;
				}
			}
			if (CoordinateToken(r.Peek))
			{
				ReadCoordinates(r, 3);
			}
			else
			{
				SyntaxTarget(r, players: false, single: true);
			}
			if (!r.Has)
			{
				break;
			}
			if (r.Peek == "facing")
			{
				r.Read();
				if (r.Peek == "entity")
				{
					r.Read();
					SyntaxTarget(r, players: false, single: true);
					if (r.Has)
					{
						ReadAnchor(r);
					}
				}
				else
				{
					ReadCoordinates(r, 3);
				}
			}
			else
			{
				ReadCoordinates(r, 2);
			}
			break;
		case "xp":
		case "experience":
		{
			string peek = r.Peek;
			OneOf(r, "add", "set", "query");
			SyntaxTarget(r, players: true, peek == "query");
			if (peek == "query")
			{
				OneOf(r, "points", "levels");
				break;
			}
			r.Int((!(peek == "set")) ? int.MinValue : 0);
			if (r.Has)
			{
				OneOf(r, "points", "levels");
			}
			break;
		}
		case "difficulty":
			if (r.Has)
			{
				OneOf(r, "peaceful", "easy", "normal", "hard");
			}
			break;
		case "gamerule":
		{
			string text = SyntaxId(r, (string id) => id.StartsWith("minecraft:") && MinecraftCommandRules.Keys.Contains(id.Substring(10)), "game_rule");
			if (r.Has)
			{
				if (MinecraftCommandRules.IsInteger(text))
				{
					r.Int((!text.EndsWith("max_command_sequence_length", StringComparison.Ordinal)) ? 1 : 0);
				}
				else
				{
					r.Bool();
				}
			}
			break;
		}
		case "tag":
		{
			SyntaxTarget(r);
			string peek5 = r.Peek;
			OneOf(r, "add", "remove", "list");
			if (peek5 != "list")
			{
				r.String();
			}
			break;
		}
		case "help":
			if (r.Has)
			{
				MinecraftCommandToken minecraftCommandToken = r.Read();
				if (!Usage.ContainsKey(minecraftCommandToken.text))
				{
					throw new MinecraftCommandException("Unknown command", minecraftCommandToken.start);
				}
			}
			break;
		case "tell":
		case "msg":
		case "w":
		case "tellraw":
			SyntaxTarget(r, players: true);
			goto case "say";
		case "say":
		case "me":
			if (!r.Has)
			{
				r.Read();
			}
			if (command == "tellraw")
			{
				TextComponent(r.Input.Substring(r.Cursor));
			}
			r.Index = r.Tokens.Count;
			break;
		default:
			throw new MinecraftCommandException("Unknown or incomplete command, see below for error", 0);
		}
		r.End();
		return Ok("", 0);
	}

	private void SyntaxSlots(MinecraftCommandReader reader)
	{
		MinecraftCommandToken minecraftCommandToken = reader.Read();
		try
		{
			Slots(minecraftCommandToken.text, Manager.GetComponent<MinecraftInventory>());
		}
		catch (MinecraftCommandException ex)
		{
			throw new MinecraftCommandException(ex.Message, minecraftCommandToken.start);
		}
	}

	private static string TextColor(string raw)
	{
		string text = SnbtString(raw);
		int num = Array.IndexOf(TextColors, text);
		if (num >= 0)
		{
			return "§" + "0123456789abcdef"[num];
		}
		if (text.Length == 7 && text[0] == '#' && int.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var _))
		{
			return "§" + text.ToLowerInvariant();
		}
		throw new MinecraftCommandException("Unknown text color '" + text + "'");
	}

	private static bool StyleBool(string key, string raw)
	{
		RequireMobBool(key, raw);
		return SummonBool(raw);
	}

	public static string TextComponent(string raw)
	{
		return RenderTextComponent(raw, default(TextStyle), 0);
	}

	private static string RenderTextComponent(string raw, TextStyle inherited, int depth)
	{
		if (depth > 64)
		{
			throw new MinecraftCommandException("Text component nesting is too deep");
		}
		raw = raw.Trim();
		if (raw.StartsWith("["))
		{
			List<string> list = NbtList(raw);
			if (list.Count == 0)
			{
				throw new MinecraftCommandException("Text component list cannot be empty");
			}
			TextStyle first = inherited;
			if (list[0].TrimStart().StartsWith("{"))
			{
				first = ReadTextStyle(ComponentMap(list[0]), inherited);
			}
			return string.Concat(RenderTextComponent(list[0], inherited, depth + 1), string.Concat(from p in list.Skip(1)
				select RenderTextComponent(p, first, depth + 1)));
		}
		if (!raw.StartsWith("{"))
		{
			return StyledText(SnbtString(raw), inherited, default(TextStyle));
		}
		Dictionary<string, string> dictionary = ComponentMap(raw);
		TextStyle style = ReadTextStyle(dictionary, inherited);
		string text;
		if (dictionary.TryGetValue("text", out var value))
		{
			text = SnbtString(value);
		}
		else if (dictionary.TryGetValue("translate", out value))
		{
			string text2 = SnbtString(value);
			string text3 = Text(text2);
			if (text3 == text2 && dictionary.TryGetValue("fallback", out var value2))
			{
				text3 = SnbtString(value2);
			}
			string value3;
			List<string> args = (dictionary.TryGetValue("with", out value3) ? NbtList(value3) : new List<string>());
			int next = 0;
			text = Regex.Replace(text3, "%(?:(\\d+)\\$)?([sd%])", delegate(Match m)
			{
				if (m.Groups[2].Value == "%")
				{
					return "%";
				}
				int num = (m.Groups[1].Success ? (int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) - 1) : next++);
				return (num < 0 || num >= args.Count) ? m.Value : ("§r" + RenderTextComponent(args[num], style, depth + 1) + "§r" + style.Codes);
			});
		}
		else
		{
			if (!dictionary.ContainsKey("extra"))
			{
				throw new MinecraftCommandException("Text component requires text or translate");
			}
			text = "";
		}
		string text4 = StyledText(text, style, default(TextStyle));
		if (dictionary.TryGetValue("extra", out value))
		{
			foreach (string item in NbtList(value))
			{
				text4 += RenderTextComponent(item, style, depth + 1);
			}
		}
		return text4;
	}

	private static TextStyle ReadTextStyle(Dictionary<string, string> fields, TextStyle inherited)
	{
		TextStyle result = inherited;
		if (fields.TryGetValue("color", out var value))
		{
			result.color = TextColor(value);
		}
		if (fields.TryGetValue("bold", out value))
		{
			result.bold = StyleBool("bold", value);
		}
		if (fields.TryGetValue("italic", out value))
		{
			result.italic = StyleBool("italic", value);
		}
		if (fields.TryGetValue("underlined", out value))
		{
			result.underlined = StyleBool("underlined", value);
		}
		if (fields.TryGetValue("strikethrough", out value))
		{
			result.strikethrough = StyleBool("strikethrough", value);
		}
		if (fields.TryGetValue("obfuscated", out value))
		{
			result.obfuscated = StyleBool("obfuscated", value);
		}
		return result;
	}

	private static string StyledText(string text, TextStyle style, TextStyle parent)
	{
		if (text.Length == 0)
		{
			return text;
		}
		string codes = style.Codes;
		if (codes.Length != 0)
		{
			return codes + text + "§r" + parent.Codes;
		}
		return text;
	}
}
