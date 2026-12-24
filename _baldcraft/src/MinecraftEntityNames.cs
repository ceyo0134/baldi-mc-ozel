using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(30000)]
public sealed class MinecraftEntityNames : MonoBehaviour
{
	private sealed class NamedVisual
	{
		public MinecraftNpcHealth health;

		public Renderer[] renderers;

		public float refresh;

		public readonly Dictionary<Renderer, Material[]> originals = new Dictionary<Renderer, Material[]>();

		public readonly Dictionary<Renderer, Color> woolColors = new Dictionary<Renderer, Color>();
	}

	private readonly Dictionary<MinecraftNpcHealth, NamedVisual> named = new Dictionary<MinecraftNpcHealth, NamedVisual>();

	private readonly Dictionary<Material, Material> flipped = new Dictionary<Material, Material>();

	private readonly Dictionary<Material, Material> unflipped = new Dictionary<Material, Material>();

	private readonly List<MinecraftNpcHealth> remove = new List<MinecraftNpcHealth>();

	private MaterialPropertyBlock propertyBlock;

	private MinecraftIntegrationManager manager;

	private MinecraftPlayerController motor;

	private MinecraftInventory inventory;

	private MinecraftCombat combat;

	private MinecraftNpcHealth picked;

	private int pickFrame = -1;

	private static Color[] sheepColors;

	private MaterialPropertyBlock properties => propertyBlock ?? (propertyBlock = new MaterialPropertyBlock());

	private void Resolve()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
			motor = GetComponent<MinecraftPlayerController>();
			inventory = GetComponent<MinecraftInventory>();
			combat = GetComponent<MinecraftCombat>();
		}
	}

	public static void ClearClonedRenderOverrides(GameObject clone)
	{
		MinecraftEntityNames minecraftEntityNames = ((MinecraftIntegrationManager.Instance != null) ? MinecraftIntegrationManager.Instance.GetComponent<MinecraftEntityNames>() : null);
		if (minecraftEntityNames == null || minecraftEntityNames.unflipped.Count == 0)
		{
			return;
		}
		Renderer[] componentsInChildren = clone.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			Material[] sharedMaterials = renderer.sharedMaterials;
			bool flag = false;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] != null && minecraftEntityNames.unflipped.TryGetValue(sharedMaterials[j], out var value))
				{
					sharedMaterials[j] = value;
					flag = true;
				}
			}
			if (flag)
			{
				renderer.sharedMaterials = sharedMaterials;
			}
		}
	}

	public bool TryUse(int slot)
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator || slot < 0 || slot >= inventory.slots.Length)
		{
			return false;
		}
		MinecraftItemStack minecraftItemStack = inventory.slots[slot];
		if (minecraftItemStack == null || minecraftItemStack.IsEmpty || minecraftItemStack.id != "minecraft:name_tag" || minecraftItemStack.components == null || !minecraftItemStack.components.TryGetValue("minecraft:custom_name", out var value))
		{
			return false;
		}
		List<MinecraftNpcHealth> list = combat.FindTargets(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
		if (list.Count == 0)
		{
			return false;
		}
		MinecraftNpcHealth minecraftNpcHealth = list[0];
		if (!minecraftNpcHealth.IsAvailable)
		{
			return false;
		}
		minecraftNpcHealth.SetCustomName(MinecraftCommandDispatcher.TextComponent(value));
		minecraftNpcHealth.PersistenceRequired = true;
		if (!manager.isCreative)
		{
			inventory.Remove(slot, 1);
		}
		motor.TriggerSwing();
		return true;
	}

	private Material FlipMaterial(Material original, bool sprite)
	{
		if (original == null)
		{
			return null;
		}
		if (unflipped.TryGetValue(original, out var _))
		{
			return original;
		}
		if (flipped.TryGetValue(original, out var value2))
		{
			return value2;
		}
		Shader shader = Resources.Load<Shader>("MinecraftNamedEntity");
		if (shader == null)
		{
			return original;
		}
		Material material = new Material(shader)
		{
			name = original.name + " (name rotation)",
			mainTexture = original.mainTexture,
			renderQueue = original.renderQueue
		};
		string[] array = new string[3] { "_Color", "_Overlay", "_UseOverlay" };
		foreach (string text in array)
		{
			if (original.HasProperty(text))
			{
				if (text == "_Color")
				{
					material.SetColor(text, original.GetColor(text));
				}
				else if (text == "_Overlay")
				{
					material.SetTexture(text, original.GetTexture(text));
				}
				else
				{
					material.SetFloat(text, original.GetFloat(text));
				}
			}
		}
		bool flag = original.renderQueue >= 3000;
		material.SetFloat("_SrcBlend", (!flag) ? 1 : 5);
		material.SetFloat("_DstBlend", flag ? 10 : 0);
		material.SetFloat("_ZWrite", (!flag) ? 1 : 0);
		material.SetFloat("_VertexTint", sprite ? 1 : 0);
		material.SetFloat("_EntityLight", (original.shader != null && original.shader.name == "Minecraft/Entity") ? 1 : 0);
		flipped[original] = material;
		unflipped[material] = original;
		return material;
	}

	private void RestoreFlip(NamedVisual state)
	{
		foreach (KeyValuePair<Renderer, Material[]> original in state.originals)
		{
			if (original.Key == null)
			{
				continue;
			}
			Material[] sharedMaterials = original.Key.sharedMaterials;
			bool flag = false;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				if (sharedMaterials[i] != null && unflipped.TryGetValue(sharedMaterials[i], out var value))
				{
					sharedMaterials[i] = value;
					flag = true;
				}
			}
			if (flag)
			{
				original.Key.sharedMaterials = sharedMaterials;
			}
		}
		state.originals.Clear();
	}

	private void Flip(NamedVisual state)
	{
		MinecraftNpcHealth health = state.health;
		float unitsPerBlock = motor.unitsPerBlock;
		Bounds bodyBounds = health.BodyBounds;
		Vector3 vector = health.FeetPosition + Vector3.up * ((bodyBounds.size.y + 0.1f * unitsPerBlock) / 2f);
		Renderer[] renderers = state.renderers;
		foreach (Renderer renderer in renderers)
		{
			if (renderer == null || renderer is ParticleSystemRenderer || renderer is LineRenderer || renderer is TrailRenderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			bool flag = false;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (!(material == null))
				{
					if (!state.originals.ContainsKey(renderer))
					{
						state.originals[renderer] = sharedMaterials;
					}
					Material material2 = FlipMaterial(material, renderer is SpriteRenderer);
					if (material != material2)
					{
						sharedMaterials[j] = material2;
						flag = true;
					}
				}
			}
			if (flag)
			{
				renderer.sharedMaterials = sharedMaterials;
			}
			Vector3 vector2 = ((renderer is SpriteRenderer) ? renderer.transform.forward : health.transform.forward);
			vector2.y = 0f;
			if (vector2.sqrMagnitude < 0.01f)
			{
				vector2 = Vector3.forward;
			}
			vector2.Normalize();
			renderer.GetPropertyBlock(properties);
			properties.SetVector("_NameCenter", new Vector4(vector.x, vector.y, vector.z, 1f));
			properties.SetVector("_NameAxis", new Vector4(vector2.x, vector2.y, vector2.z, 0f));
			renderer.SetPropertyBlock(properties);
		}
	}

	private static Color SheepColor(float ticks)
	{
		if (sheepColors == null)
		{
			sheepColors = new Color[16];
			for (int i = 0; i < 16; i++)
			{
				Color color = MinecraftBanner.DyeColor(MinecraftCompanionData.Dyes[i]);
				sheepColors[i] = ((i == 0) ? new Color32(230, 230, 230, byte.MaxValue) : new Color32((byte)Mathf.FloorToInt(color.r * 255f * 0.75f), (byte)Mathf.FloorToInt(color.g * 255f * 0.75f), (byte)Mathf.FloorToInt(color.b * 255f * 0.75f), byte.MaxValue));
			}
		}
		int num = Mathf.FloorToInt(ticks / 25f);
		Color color2 = sheepColors[num % 16];
		Color color3 = sheepColors[(num + 1) % 16];
		float t = ticks / 25f - (float)num;
		return new Color32((byte)Mathf.FloorToInt(Mathf.Lerp(color2.r, color3.r, t) * 255f), (byte)Mathf.FloorToInt(Mathf.Lerp(color2.g, color3.g, t) * 255f), (byte)Mathf.FloorToInt(Mathf.Lerp(color2.b, color3.b, t) * 255f), byte.MaxValue);
	}

	private void Wool(NamedVisual state)
	{
		if (!(state.health.EntityId == "minecraft:sheep") || !(state.health.CustomName == "jeb_"))
		{
			foreach (KeyValuePair<Renderer, Color> woolColor in state.woolColors)
			{
				if (woolColor.Key != null)
				{
					woolColor.Key.GetPropertyBlock(properties);
					MinecraftEntityWorld.Actor actor = GetComponent<MinecraftEntityWorld>()?.FindActor(state.health);
					properties.SetColor("_Color", (actor != null) ? MinecraftEntityPose.SheepFleeceTint(actor.SheepColor) : woolColor.Value);
					woolColor.Key.SetPropertyBlock(properties);
				}
			}
			state.woolColors.Clear();
			return;
		}
		MinecraftEntityWorld component = GetComponent<MinecraftEntityWorld>();
		MinecraftEntityWorld.Actor actor2 = ((component != null) ? component.FindActor(state.health) : null);
		float b = ((actor2 != null) ? ((float)(actor2.age - 1) + motor.RenderAlpha) : ((float)motor.WorldTickCount + motor.RenderAlpha));
		Color value = ((state.health.HurtTicks > 0) ? new Color(1f, 0.35f, 0.35f) : SheepColor(Mathf.Max(0f, b) + (float)(state.health.GetInstanceID() & 0xF) * 25f));
		Renderer[] renderers = state.renderers;
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null) && !(renderer.sharedMaterial == null) && renderer.sharedMaterial.name.Contains("sheep_wool"))
			{
				renderer.GetPropertyBlock(properties);
				if (!state.woolColors.ContainsKey(renderer))
				{
					state.woolColors[renderer] = (properties.HasColor("_Color") ? properties.GetColor("_Color") : Color.white);
				}
				properties.SetColor("_Color", value);
				renderer.SetPropertyBlock(properties);
			}
		}
	}

	private void LateUpdate()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode)
		{
			RestoreAll();
			return;
		}
		foreach (MinecraftNpcHealth item in MinecraftNpcHealth.All)
		{
			if (!(item == null) && item.CustomName != null && item.IsAvailable)
			{
				if (!named.TryGetValue(item, out var value))
				{
					value = new NamedVisual
					{
						health = item
					};
					named[item] = value;
				}
				if (value.renderers == null || Time.unscaledTime >= value.refresh)
				{
					value.renderers = item.GetComponentsInChildren<Renderer>(includeInactive: true);
					value.refresh = Time.unscaledTime + 0.5f;
				}
				if (item.CustomName == "Dinnerbone" || item.CustomName == "Grumm")
				{
					Flip(value);
				}
				else
				{
					RestoreFlip(value);
				}
				Wool(value);
			}
		}
		remove.Clear();
		foreach (KeyValuePair<MinecraftNpcHealth, NamedVisual> item2 in named)
		{
			if (item2.Key == null || item2.Key.CustomName == null || !item2.Key.IsAvailable)
			{
				RestoreFlip(item2.Value);
				if (item2.Key != null)
				{
					Wool(item2.Value);
				}
				remove.Add(item2.Key);
			}
		}
		foreach (MinecraftNpcHealth item3 in remove)
		{
			named.Remove(item3);
		}
	}

	private void OnGUI()
	{
		Resolve();
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused || manager.minecraftCamera == null || Event.current.type != EventType.Repaint)
		{
			return;
		}
		Camera component = manager.minecraftCamera.GetComponent<Camera>();
		if (component == null)
		{
			return;
		}
		if (pickFrame != Time.frameCount)
		{
			pickFrame = Time.frameCount;
			List<MinecraftNpcHealth> list = combat.FindTargets(manager.minecraftCamera.GetComponent<MinecraftCamera>().InteractionRay(), combat.BaseAttackRange + (float)(manager.isCreative ? 2 : 0));
			picked = ((list.Count > 0) ? list[0] : null);
		}
		foreach (KeyValuePair<MinecraftNpcHealth, NamedVisual> item in named)
		{
			MinecraftNpcHealth key = item.Key;
			if (key == null || !key.IsAvailable || string.IsNullOrEmpty(key.CustomName) || (!key.CustomNameVisible && key != picked) || key.Amplifier("invisibility") >= 0 || key.IsMounted)
			{
				continue;
			}
			float unitsPerBlock = motor.unitsPerBlock;
			if (!(Vector3.Distance(component.transform.position, key.FeetPosition) / unitsPerBlock >= 64f))
			{
				Vector3 position = key.FeetPosition + Vector3.up * (key.BodyBounds.size.y + 0.5f * unitsPerBlock);
				Vector3 vector = component.WorldToScreenPoint(position);
				if (!(vector.z <= 0f))
				{
					float num = 0.025f * unitsPerBlock * (float)Screen.height / (2f * Mathf.Tan(component.fieldOfView * (MathF.PI / 180f) / 2f) * vector.z);
					float num2 = MinecraftGuiFont.Width(key.CustomName, num);
					float num3 = vector.x - num2 / 2f;
					float num4 = (float)Screen.height - vector.y - 9f * num;
					Color color = GUI.color;
					GUI.color = new Color(0f, 0f, 0f, 0.25f);
					GUI.DrawTexture(new Rect(num3 - num, num4 - num, num2 + 2f * num, 10f * num), Texture2D.whiteTexture);
					GUI.color = color;
					MinecraftGuiFont.Draw(key.CustomName, num3, num4, num, Color.white, shadow: false);
				}
			}
		}
	}

	private void RestoreAll()
	{
		foreach (NamedVisual value in named.Values)
		{
			RestoreFlip(value);
			foreach (KeyValuePair<Renderer, Color> woolColor in value.woolColors)
			{
				if (woolColor.Key != null)
				{
					woolColor.Key.GetPropertyBlock(properties);
					properties.SetColor("_Color", woolColor.Value);
					woolColor.Key.SetPropertyBlock(properties);
				}
			}
		}
		named.Clear();
	}

	private void OnDisable()
	{
		RestoreAll();
	}

	private void OnDestroy()
	{
		RestoreAll();
		foreach (Material value in flipped.Values)
		{
			if (value != null)
			{
				UnityEngine.Object.Destroy(value);
			}
		}
		flipped.Clear();
		unflipped.Clear();
	}
}
