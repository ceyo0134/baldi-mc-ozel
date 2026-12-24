using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftStonecutterData
{
	[Serializable]
	public sealed class Recipe
	{
		public string id;

		public string result;

		public string[] ingredients;

		public int count;

		public MinecraftItemStack Output => new MinecraftItemStack(result, count);
	}

	[Serializable]
	private sealed class Catalog
	{
		public Recipe[] recipes;
	}

	private static Dictionary<string, List<Recipe>> inputs;

	private static readonly List<Recipe> empty = new List<Recipe>();

	public static IReadOnlyList<Recipe> ForInput(MinecraftItemStack stack)
	{
		if (inputs == null)
		{
			inputs = new Dictionary<string, List<Recipe>>();
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/stonecutting26_3");
			if (textAsset != null)
			{
				Recipe[] recipes = JsonUtility.FromJson<Catalog>(textAsset.text).recipes;
				foreach (Recipe recipe in recipes)
				{
					string[] ingredients = recipe.ingredients;
					foreach (string key in ingredients)
					{
						if (!inputs.TryGetValue(key, out var value))
						{
							value = (inputs[key] = new List<Recipe>());
						}
						value.Add(recipe);
					}
				}
			}
		}
		if (stack == null || stack.IsEmpty || !inputs.TryGetValue(stack.id, out var value2))
		{
			return empty;
		}
		return value2;
	}
}
