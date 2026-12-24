using System;
using System.Collections.Generic;
using System.Linq;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftExplosives : MonoBehaviour
{
	private readonly List<MinecraftPrimedTnt> primed = new List<MinecraftPrimedTnt>();

	private MinecraftIntegrationManager manager;

	public int PrimedCount => primed.Count((MinecraftPrimedTnt t) => t != null && t.FuseTicks > 0);

	private void Awake()
	{
		manager = GetComponent<MinecraftIntegrationManager>();
	}

	public void EnterMode()
	{
		foreach (MinecraftPrimedTnt item in primed)
		{
			if (item != null)
			{
				item.gameObject.SetActive(value: true);
			}
		}
	}

	public void ExitMode()
	{
		foreach (MinecraftPrimedTnt item in primed)
		{
			if (item != null)
			{
				item.gameObject.SetActive(value: false);
			}
		}
	}

	public void Tick()
	{
		if (manager == null || !manager.isMinecraftMode || manager.WorldPaused)
		{
			return;
		}
		MinecraftPrimedTnt[] array = primed.ToArray();
		foreach (MinecraftPrimedTnt minecraftPrimedTnt in array)
		{
			if (minecraftPrimedTnt != null)
			{
				minecraftPrimedTnt.SimulateTick();
			}
		}
		primed.RemoveAll((MinecraftPrimedTnt t) => t == null || t.FuseTicks <= 0);
	}

	public bool TryIgnite(int slot)
	{
		if (manager == null || !manager.isMinecraftMode || manager.InputBlocked || manager.isSpectator || manager.isAdventure)
		{
			return false;
		}
		MinecraftInventory component = GetComponent<MinecraftInventory>();
		MinecraftItemStack slot2 = component.GetSlot(slot);
		if (slot2.id != "minecraft:flint_and_steel" && slot2.id != "minecraft:fire_charge")
		{
			return false;
		}
		MinecraftBlockWorld.Target target = GetComponent<MinecraftBlockWorld>().FindTarget();
		if (target == null || target.placed == null || target.placed.blockId != "minecraft:tnt")
		{
			return false;
		}
		GameObject gameObject = PrimeBlock(target.placed);
		if (gameObject == null)
		{
			return false;
		}
		gameObject.GetComponent<MinecraftPrimedTnt>().OwnerName = ((MinecraftChatSystem.Instance != null) ? MinecraftChatSystem.Instance.playerName : "Player");
		if (!manager.isCreative)
		{
			if (slot2.id == "minecraft:fire_charge")
			{
				component.Remove(slot, 1);
			}
			else
			{
				component.DamageSlot(slot, 1);
			}
		}
		GetComponent<MinecraftPlayerController>().TriggerSwing();
		MinecraftAudio.PlayAt("item.flintandsteel.use", target.point);
		return true;
	}

	public static GameObject PrimeBlock(MinecraftPlacedBlock block, int fuseTicks = 80, bool refresh = true)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || block == null || block.blockId != "minecraft:tnt")
		{
			return null;
		}
		Vector3 position = MinecraftBlockWorld.CellOrigin(block.cell) + new Vector3(0.5f, 0f, 0.5f) * 2.5f;
		if (!instance.GetComponent<MinecraftBlockWorld>().RemoveForPriming(block))
		{
			return null;
		}
		GameObject result = Prime(position, fuseTicks);
		if (refresh)
		{
			Physics.SyncTransforms();
		}
		return result;
	}

	public static GameObject Prime(Vector3 position, int fuseTicks = 80)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode)
		{
			return null;
		}
		MinecraftExplosives minecraftExplosives = instance.GetComponent<MinecraftExplosives>();
		if (minecraftExplosives == null)
		{
			minecraftExplosives = instance.gameObject.AddComponent<MinecraftExplosives>();
		}
		GameObject obj = new GameObject("Primed TNT");
		MinecraftPrimedTnt minecraftPrimedTnt = obj.AddComponent<MinecraftPrimedTnt>();
		minecraftPrimedTnt.Initialize(instance, position, fuseTicks);
		minecraftExplosives.primed.Add(minecraftPrimedTnt);
		MinecraftAudio.PlayAt("entity.tnt.primed", position);
		MinecraftSculk.Emit(10, position, player: false);
		return obj;
	}

	public static void Explode(Vector3 center, float radius = 4f, GameObject source = null, bool destroyBlocks = true, bool createFire = false)
	{
		MinecraftIntegrationManager instance = MinecraftIntegrationManager.Instance;
		if (instance == null || !instance.isMinecraftMode || radius <= 0f)
		{
			return;
		}
		radius = Mathf.Min(radius, 16f);
		MinecraftPlayerController minecraftController = instance.minecraftController;
		float unitsPerBlock = minecraftController.unitsPerBlock;
		MinecraftPlayerStats component = instance.GetComponent<MinecraftPlayerStats>();
		float num = radius * 2f;
		MinecraftLargeFireball minecraftLargeFireball = ((source != null) ? source.GetComponent<MinecraftLargeFireball>() : null);
		MinecraftBossProjectile minecraftBossProjectile = ((source != null) ? source.GetComponent<MinecraftBossProjectile>() : null);
		MinecraftCrystalExplosionSource minecraftCrystalExplosionSource = ((source != null) ? source.GetComponent<MinecraftCrystalExplosionSource>() : null);
		MinecraftNpcHealth minecraftNpcHealth = ((minecraftCrystalExplosionSource != null) ? minecraftCrystalExplosionSource.OwnerNpc : ((minecraftLargeFireball != null) ? minecraftLargeFireball.OwnerNpc : ((minecraftBossProjectile != null) ? minecraftBossProjectile.OwnerNpc : ((source != null) ? source.GetComponent<MinecraftNpcHealth>() : null))));
		MinecraftPrimedTnt minecraftPrimedTnt = ((source != null) ? source.GetComponent<MinecraftPrimedTnt>() : null);
		string text = ((!(minecraftCrystalExplosionSource != null) || !minecraftCrystalExplosionSource.PlayerOwned) ? ((minecraftLargeFireball != null) ? minecraftLargeFireball.OwnerName : ((minecraftNpcHealth != null) ? minecraftNpcHealth.DisplayName : ((minecraftPrimedTnt != null) ? minecraftPrimedTnt.OwnerName : null))) : MinecraftChatSystem.Instance?.playerName);
		bool flag = ((minecraftCrystalExplosionSource != null) ? minecraftCrystalExplosionSource.PlayerOwned : ((minecraftLargeFireball != null) ? minecraftLargeFireball.PlayerOwned : (minecraftPrimedTnt != null)));
		MinecraftFluids component2 = instance.GetComponent<MinecraftFluids>();
		DBox bounds = new DBox(minecraftController.ToBlocks(center) - new DVec(0.01, 0.01, 0.01), minecraftController.ToBlocks(center) + new DVec(0.01, 0.01, 0.01));
		if (destroyBlocks && (((minecraftNpcHealth == null) | flag) || MinecraftCommandRules.GetBool("mob_griefing")) && (source == null || component2 == null || !component2.TouchingWater(bounds)))
		{
			instance.GetComponent<MinecraftPaintings>()?.Explode(center, num);
		}
		if (destroyBlocks && (((minecraftNpcHealth == null) | flag) || MinecraftCommandRules.GetBool("mob_griefing")) && (source == null || component2 == null || !component2.TouchingWater(bounds)))
		{
			instance.GetComponent<MinecraftItemFrames>()?.Explode(center, num);
		}
		if (destroyBlocks && (((minecraftNpcHealth == null) | flag) || MinecraftCommandRules.GetBool("mob_griefing")))
		{
			instance.GetComponent<MinecraftCushions>()?.Explode(center, num * unitsPerBlock);
		}
		MinecraftSculk.Emit(15, center, flag, sneaking: false, minecraftNpcHealth, minecraftLargeFireball != null || minecraftBossProjectile != null);
		if (!instance.isSpectator && minecraftController.Simulation != null && ((!(minecraftLargeFireball != null) && !(minecraftBossProjectile != null)) || !instance.isCreative))
		{
			DBox bounds2 = minecraftController.Simulation.Bounds;
			Bounds box = new Bounds(minecraftController.ToWorld((bounds2.min + bounds2.max) * 0.5), minecraftController.ToWorld(bounds2.max - bounds2.min));
			float num2 = Vector3.Distance(instance.transform.position, center) / unitsPerBlock / num;
			if (num2 <= 1f)
			{
				float num3 = Exposure(center, box, minecraftController);
				float num4 = (1f - num2) * num3;
				string text2 = (string.IsNullOrEmpty(text) ? "minecraft:explosion" : "minecraft:player_explosion");
				MinecraftDeathMessageContext.Record(text2, text, (minecraftPrimedTnt != null) ? "Primed TNT" : ((minecraftLargeFireball != null) ? "Fireball" : text));
				component.DamageByType(Damage(radius, num2, num3), text2, center, minecraftNpcHealth != null, 0f, suppressKnockback: true);
				if (!instance.isCreative || !minecraftController.Simulation.flying)
				{
					Vector3 normalized = (instance.transform.position + Vector3.up * minecraftController.EyeHeight * unitsPerBlock - center).normalized;
					float num5 = Mathf.Clamp01((float)instance.GetComponent<MinecraftInventory>().GetArmorEnchantment("blast_protection") * 0.15f);
					minecraftController.Simulation.velocity += new DVec(normalized.x, normalized.y, normalized.z) * (num4 * (1f - num5));
				}
			}
		}
		MinecraftNpcHealth[] array = MinecraftNpcHealth.All.ToArray();
		foreach (MinecraftNpcHealth minecraftNpcHealth2 in array)
		{
			if (minecraftNpcHealth2 == null || !minecraftNpcHealth2.IsAvailable || minecraftNpcHealth2.gameObject == source)
			{
				continue;
			}
			float num6 = Vector3.Distance(minecraftNpcHealth2.FeetPosition, center) / unitsPerBlock / num;
			if (!(num6 > 1f))
			{
				float num7 = Exposure(center, minecraftNpcHealth2.HitBounds, minecraftController);
				float num8 = (1f - num6) * num7;
				if (minecraftNpcHealth2.DamageByType(Damage(radius, num6, num7), (!(minecraftLargeFireball != null) && !(minecraftBossProjectile != null) && !(minecraftCrystalExplosionSource != null)) ? ((Vector3?)null) : (flag ? new Vector3?(instance.transform.position) : new Vector3?((minecraftNpcHealth != null) ? minecraftNpcHealth.FeetPosition : center)), "minecraft:explosion", (minecraftCrystalExplosionSource != null) ? flag : (minecraftBossProjectile == null && ((minecraftLargeFireball == null) | flag)), minecraftNpcHealth) & flag)
				{
					instance.GetComponent<MinecraftCombat>().NotifyPlayerAttack(minecraftNpcHealth2);
				}
				Vector3 normalized2 = (minecraftNpcHealth2.HitBounds.center - center).normalized;
				minecraftNpcHealth2.Push(new DVec(normalized2.x, normalized2.y, normalized2.z) * num8);
			}
		}
		instance.GetComponent<MinecraftEndCrystals>()?.Explode(center, num, minecraftNpcHealth, flag);
		if (destroyBlocks)
		{
			DestroyBlocks(center, radius, instance, source, createFire);
		}
		MinecraftAudio.PlayAt("entity.generic.explode", center, 4f, (1f + (UnityEngine.Random.value - UnityEngine.Random.value) * 0.2f) * 0.7f);
		MinecraftBlastVisual.Spawn(center, radius * unitsPerBlock);
	}

	public static float Damage(float radius, float normalizedDistance, float exposure)
	{
		double num = (1f - normalizedDistance) * exposure;
		return (float)((num * num + num) / 2.0 * 7.0 * (double)(radius * 2f) + 1.0);
	}

	public static float Exposure(Vector3 center, Bounds box, MinecraftPlayerController motor)
	{
		float unitsPerBlock = motor.unitsPerBlock;
		double num = 1.0 / ((double)(box.size.x / unitsPerBlock * 2f) + 1.0);
		double num2 = 1.0 / ((double)(box.size.y / unitsPerBlock * 2f) + 1.0);
		double num3 = 1.0 / ((double)(box.size.z / unitsPerBlock * 2f) + 1.0);
		double num4 = (1.0 - Math.Floor(1.0 / num) * num) / 2.0;
		double num5 = (1.0 - Math.Floor(1.0 / num3) * num3) / 2.0;
		int num6 = 0;
		int num7 = 0;
		for (double num8 = 0.0; num8 <= 1.0; num8 += num)
		{
			for (double num9 = 0.0; num9 <= 1.0; num9 += num2)
			{
				for (double num10 = 0.0; num10 <= 1.0; num10 += num3)
				{
					Vector3 vector = new Vector3((float)((double)box.min.x + (double)box.size.x * num8 + num4 * (double)unitsPerBlock), (float)((double)box.min.y + (double)box.size.y * num9), (float)((double)box.min.z + (double)box.size.z * num10 + num5 * (double)unitsPerBlock));
					Vector3 vector2 = center - vector;
					bool flag = false;
					RaycastHit[] array = Physics.RaycastAll(vector, vector2.normalized, vector2.magnitude, -1, QueryTriggerInteraction.Ignore);
					for (int i = 0; i < array.Length; i++)
					{
						RaycastHit raycastHit = array[i];
						if (!motor.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.collider.GetComponentInParent<MinecraftPrimedTnt>() == null && raycastHit.collider.GetComponentInParent<MinecraftProjectile>() == null)
						{
							flag = true;
							break;
						}
					}
					num7++;
					if (!flag)
					{
						num6++;
					}
				}
			}
		}
		if (num7 != 0)
		{
			return (float)num6 / (float)num7;
		}
		return 0f;
	}

	private static void DestroyBlocks(Vector3 center, float radius, MinecraftIntegrationManager manager, GameObject source, bool createFire = false)
	{
		MinecraftBlockWorld component = manager.GetComponent<MinecraftBlockWorld>();
		float num = 2.5f;
		bool flag = source != null && (source.GetComponent<MinecraftBossProjectile>()?.Dangerous ?? false);
		Dictionary<string, MinecraftBlockWorld.Target> dictionary = new Dictionary<string, MinecraftBlockWorld.Target>();
		HashSet<Vector3Int> hashSet = (createFire ? new HashSet<Vector3Int>() : null);
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				for (int k = 0; k < 16; k++)
				{
					if (i != 0 && i != 15 && j != 0 && j != 15 && k != 0 && k != 15)
					{
						continue;
					}
					Vector3 normalized = new Vector3((float)i / 15f * 2f - 1f, (float)j / 15f * 2f - 1f, (float)k / 15f * 2f - 1f).normalized;
					float num2 = radius * (0.7f + UnityEngine.Random.value * 0.6f);
					RaycastHit[] array = Physics.RaycastAll(center, normalized, num2 / 0.22500001f * 0.3f * num, -1, QueryTriggerInteraction.Ignore);
					Array.Sort(array, (RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance));
					int num3 = 0;
					float num4 = 0f;
					while (num2 > 0f)
					{
						while (num3 < array.Length && array[num3].distance <= num4 + 0.3f * num)
						{
							RaycastHit hit = array[num3++];
							if (hit.collider.GetComponentInParent<MinecraftPlacedBlock>() != null || manager.minecraftController.IsSelf(hit.collider) || hit.collider.GetComponentInParent<MinecraftNpcHealth>() != null)
							{
								continue;
							}
							if (component.TryGetBlastTarget(hit, out var selected))
							{
								float num5 = MinecraftBlockCatalog.Get(selected.itemId)?.blastResistance ?? 6f;
								if (flag && !MinecraftBlockCatalog.HasTag(selected.itemId, "wither_immune"))
								{
									num5 = Mathf.Min(0.8f, num5);
								}
								num2 -= (num5 + 0.3f) * 0.3f;
								if (num2 > 0f)
								{
									dictionary[selected.Key] = selected;
								}
							}
							else if (hit.collider.GetComponentInParent<MinecraftPrimedTnt>() == null && hit.collider.GetComponentInParent<MinecraftProjectile>() == null)
							{
								num2 = 0f;
							}
						}
						Vector3Int vector3Int = MinecraftBlockWorld.WorldCell(center + normalized * num4);
						MinecraftPlacedBlock minecraftPlacedBlock = component.BlockAt(vector3Int);
						if (minecraftPlacedBlock == null)
						{
							if (num2 > 0f)
							{
								hashSet?.Add(vector3Int);
							}
						}
						else
						{
							float num6 = MinecraftBlockCatalog.Get(minecraftPlacedBlock.blockId)?.blastResistance ?? 6f;
							if (flag && !MinecraftBlockCatalog.HasTag(minecraftPlacedBlock.blockId, "wither_immune"))
							{
								num6 = Mathf.Min(0.8f, num6);
							}
							num2 -= (num6 + 0.3f) * 0.3f;
							if (num2 > 0f)
							{
								MinecraftBlockWorld.Target target = new MinecraftBlockWorld.Target
								{
									placed = minecraftPlacedBlock,
									itemId = minecraftPlacedBlock.blockId,
									bounds = new Bounds(MinecraftBlockWorld.CellOrigin(vector3Int) + Vector3.one * num / 2f, Vector3.one * num)
								};
								dictionary[target.Key] = target;
							}
							if (num2 > 0f)
							{
								hashSet?.Add(vector3Int);
							}
						}
						num4 += 0.3f * num;
						num2 -= 0.22500001f;
					}
				}
			}
		}
		string id = ((source != null && source.GetComponent<MinecraftPrimedTnt>() != null) ? "tnt_explosion_drop_decay" : ((source != null && (source.GetComponent<MinecraftNpcHealth>() != null || source.GetComponent<MinecraftLargeFireball>() != null || source.GetComponent<MinecraftBossProjectile>() != null)) ? "mob_explosion_drop_decay" : "block_explosion_drop_decay"));
		foreach (MinecraftBlockWorld.Target value in dictionary.Values)
		{
			component.BreakByExplosion(value, MinecraftCommandRules.GetBool(id) ? radius : 1f);
		}
		Physics.SyncTransforms();
		manager.minecraftController.RefreshWorld();
		if (hashSet == null)
		{
			return;
		}
		MinecraftFire component2 = manager.GetComponent<MinecraftFire>();
		if (!(component2 != null))
		{
			return;
		}
		foreach (Vector3Int item in hashSet)
		{
			if (UnityEngine.Random.Range(0, 3) != 0 || component.BlockAt(item) != null)
			{
				continue;
			}
			MinecraftPlacedBlock minecraftPlacedBlock2 = component.BlockAt(item + Vector3Int.down);
			bool flag2 = false;
			if (minecraftPlacedBlock2 != null)
			{
				MinecraftBlockDefinition minecraftBlockDefinition = MinecraftBlockCatalog.Get(minecraftPlacedBlock2.blockId);
				flag2 = minecraftBlockDefinition != null && !minecraftBlockDefinition.noOcclusion;
				Vector3Int[] array2 = new Vector3Int[6]
				{
					Vector3Int.up,
					Vector3Int.down,
					Vector3Int.left,
					Vector3Int.right,
					Vector3Int.forward,
					Vector3Int.back
				};
				foreach (Vector3Int direction in array2)
				{
					if (!MinecraftBlockConnections.IsFaceSolid(minecraftPlacedBlock2.blockId, minecraftPlacedBlock2.state, direction))
					{
						flag2 = false;
						break;
					}
				}
			}
			else
			{
				RaycastHit[] array3 = Physics.RaycastAll(MinecraftBlockWorld.CellOrigin(item) + new Vector3(0.5f, 0.01f, 0.5f) * num, Vector3.down, 0.03f * num, -1, QueryTriggerInteraction.Ignore);
				for (int num7 = 0; num7 < array3.Length; num7++)
				{
					RaycastHit raycastHit = array3[num7];
					if (!manager.minecraftController.IsSelf(raycastHit.collider) && raycastHit.collider.GetComponentInParent<MinecraftNpcHealth>() == null && raycastHit.collider.GetComponentInParent<MinecraftPlacedBlock>() == null)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (flag2)
			{
				component2.Ignite(item);
			}
		}
	}

	private void OnDestroy()
	{
		foreach (MinecraftPrimedTnt item in primed)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
	}
}
