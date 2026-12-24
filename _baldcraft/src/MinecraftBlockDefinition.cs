using System;

[Serializable]
public class MinecraftBlockDefinition
{
	public string id;

	public string itemId;

	public string displayName;

	public string blockClass;

	public string collisionKind;

	public string lootResource;

	public float hardness;

	public float blastResistance;

	public float friction = 0.6f;

	public float speedFactor = 1f;

	public float jumpFactor = 1f;

	public int experienceMin;

	public int experienceMax;

	public bool requiresCorrectTool;

	public bool noCollision;

	public bool replaceable;

	public bool noOcclusion;

	public bool propertiesKnown;

	public bool collisionExact;

	public bool multipart;

	public MinecraftBlockProperty[] defaultState;

	public MinecraftBlockPart[] parts;

	public string[] tags;

	public bool IsCustom
	{
		get
		{
			if (id != null)
			{
				return id.StartsWith("school:", StringComparison.Ordinal);
			}
			return false;
		}
	}
}
