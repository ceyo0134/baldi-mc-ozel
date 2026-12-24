using System;
using System.Collections.Generic;
using SchoolMinecraft;
using UnityEngine;

public sealed class MinecraftBoatModels : MonoBehaviour
{
	[Serializable]
	private sealed class Catalog
	{
		public MinecraftEntityModels.Model[] models;
	}

	private static readonly Dictionary<string, MinecraftEntityModels.Model> models = new Dictionary<string, MinecraftEntityModels.Model>();

	private static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();

	private static readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

	private static bool loaded;

	private Transform left;

	private Transform right;

	public static MinecraftEntityModels.Model Definition(bool raft, bool chest = false)
	{
		if (!loaded)
		{
			loaded = true;
			TextAsset textAsset = Resources.Load<TextAsset>("MinecraftBoats/models26_3");
			if (textAsset != null)
			{
				MinecraftEntityModels.Model[] array = JsonUtility.FromJson<Catalog>(textAsset.text).models;
				foreach (MinecraftEntityModels.Model model in array)
				{
					models[model.id] = model;
				}
			}
		}
		if (!models.TryGetValue((chest ? "chest_" : "") + (raft ? "raft" : "boat"), out var value))
		{
			return null;
		}
		return value;
	}

	public static MinecraftBoatModels Create(Transform parent, string wood, float units, bool chest = false)
	{
		MinecraftBoatModels minecraftBoatModels = new GameObject("26.3 " + wood + " boat").AddComponent<MinecraftBoatModels>();
		minecraftBoatModels.transform.SetParent(parent, worldPositionStays: false);
		minecraftBoatModels.transform.localScale = Vector3.one * units;
		MinecraftEntityModels.Model model = Definition(wood == "bamboo", chest);
		if (model == null)
		{
			return minecraftBoatModels;
		}
		string text = (chest ? "chest_" : "") + wood;
		if (!materials.TryGetValue(text, out var value))
		{
			value = new Material(Resources.Load<Shader>("MinecraftEntity"))
			{
				name = "Minecraft " + wood + " boat",
				mainTexture = Resources.Load<Texture2D>("MinecraftBoats/Textures/" + text)
			};
			materials.Add(text, value);
		}
		MinecraftEntityModels.Part[] parts = model.parts;
		foreach (MinecraftEntityModels.Part part in parts)
		{
			Transform transform = new GameObject(part.name).transform;
			transform.SetParent(minecraftBoatModels.transform, worldPositionStays: false);
			transform.localPosition = new Vector3(part.offset[0], 0f - part.offset[1], 0f - part.offset[2]) / 16f;
			transform.localRotation = Rotation(part.rotation[0], part.rotation[1], part.rotation[2]);
			if (part.name == "left_paddle")
			{
				minecraftBoatModels.left = transform;
			}
			if (part.name == "right_paddle")
			{
				minecraftBoatModels.right = transform;
			}
			if (part.cubes.Length != 0)
			{
				string key = model.id + "/" + part.name;
				if (!meshes.TryGetValue(key, out var value2))
				{
					value2 = MinecraftEntityModels.Build(model, part);
					meshes.Add(key, value2);
				}
				transform.gameObject.AddComponent<MeshFilter>().sharedMesh = value2;
				transform.gameObject.AddComponent<MeshRenderer>().sharedMaterial = value;
			}
		}
		minecraftBoatModels.Row(0f, 0f);
		return minecraftBoatModels;
	}

	private static Quaternion Rotation(float x, float y, float z)
	{
		return Quaternion.AngleAxis((0f - z) * 57.29578f, Vector3.forward) * Quaternion.AngleAxis((0f - y) * 57.29578f, Vector3.up) * Quaternion.AngleAxis(x * 57.29578f, Vector3.right);
	}

	public void Row(float leftTime, float rightTime)
	{
		Paddle(left, leftTime, right: false);
		Paddle(right, rightTime, right: true);
	}

	private static void Paddle(Transform paddle, float time, bool right)
	{
		if (!(paddle == null))
		{
			float x = Mathf.Lerp(-Mathf.PI / 3f, -Mathf.PI / 12f, (MinecraftPhysics.Sin(0f - time) + 1f) / 2f);
			float num = Mathf.Lerp(-Mathf.PI / 4f, Mathf.PI / 4f, (MinecraftPhysics.Sin(0f - time + 1f) + 1f) / 2f);
			paddle.localRotation = Rotation(x, right ? (Mathf.PI - num) : num, Mathf.PI / 16f);
		}
	}
}
