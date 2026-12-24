using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftContainerBlock : MonoBehaviour
{
	public MinecraftItemStack[] items;

	public MinecraftPlacedBlock Block;

	public MinecraftContainers Owner;

	public bool initialized;

	public bool sourceApplied;

	public bool removed;

	public bool powered;

	public bool playing;

	public int cooldown;

	public int scheduled = -1;

	public int burn;

	public int burnTotal;

	public int cook;

	public int cookTotal = 200;

	public int songTicks;

	public int openers;

	public int ticked;

	public float earnedExperience;

	public float open;

	public float previousOpen;

	public string customName;

	public string lastRecipe;

	public int lastInteractedSlot = -1;

	public int brewFuel;

	public int brewTime;

	public int totalBrewFuel = 20;

	public int totalBrewTime = 400;

	public float brewSpeed = 1f;

	public string brewIngredient;

	public AudioSource music;

	public BoxCollider extension;

	public readonly Dictionary<string, float> recipeExperience = new Dictionary<string, float>();

	public readonly Dictionary<string, int> cookedRecipes = new Dictionary<string, int>();

	private void OnDestroy()
	{
		if (Owner != null)
		{
			Owner.Forget(this);
		}
	}
}
