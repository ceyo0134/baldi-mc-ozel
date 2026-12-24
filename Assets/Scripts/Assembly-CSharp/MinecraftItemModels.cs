using System;
using System.Collections.Generic;
using UnityEngine;

public static class MinecraftItemModels
{
	[Serializable]
	public sealed class Model
	{
		public string id;

		public string texture;

		public float[] firstRight;

		public float[] firstLeft;

		public float[] thirdRight;

		public float[] thirdLeft;
	}

	[Serializable]
	private sealed class ModelFile
	{
		public Model[] models;
	}

	private static readonly Dictionary<string, Model> models = new Dictionary<string, Model>();

	private static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

	private static bool loaded;

	public static Model Get(string id)
	{
		if (!loaded)
		{
			loaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftData/item_models26_3");
			if (textAsset != null)
			{
				Model[] array = JsonUtility.FromJson<ModelFile>(textAsset.text).models;
				foreach (Model model in array)
				{
					models[model.id.Replace("minecraft:", "")] = model;
				}
			}
		}
		if (id == null || !models.TryGetValue(id.Replace("minecraft:", ""), out var value))
		{
			return null;
		}
		return value;
	}

	public static Texture2D Texture(string modelId)
	{
		Model model = Get(modelId);
		if (model == null || string.IsNullOrEmpty(model.texture))
		{
			return null;
		}
		if (!textures.TryGetValue(model.texture, out var value))
		{
			value = Resources.Load<Texture2D>("MinecraftItems/" + model.texture);
			textures[model.texture] = value;
		}
		return value;
	}

	public static Matrix4x4 DisplayTransform(string modelId, bool left, bool firstPerson = true)
	{
		Model model = Get(modelId);
		if (model == null)
		{
			return Matrix4x4.identity;
		}
		float[] array = ((!firstPerson) ? (left ? model.thirdLeft : model.thirdRight) : (left ? model.firstLeft : model.firstRight));
		if (array == null || array.Length != 9)
		{
			return Matrix4x4.identity;
		}
		float num = ((!left) ? 1 : (-1));
		return Matrix4x4.Translate(new Vector3(num * array[3], array[4], array[5])) * Matrix4x4.Rotate(Quaternion.AngleAxis(array[0], Vector3.right) * Quaternion.AngleAxis(num * array[1], Vector3.up) * Quaternion.AngleAxis(num * array[2], Vector3.forward)) * Matrix4x4.Scale(new Vector3(array[6], array[7], array[8]));
	}
}
