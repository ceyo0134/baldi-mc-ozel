using UnityEngine;
using UnityEngine.Serialization;

public sealed class MinecraftStartupLogos : ScriptableObject
{
	[FormerlySerializedAs("c4")]
	public Texture2D studio;

	public Texture2D mojang;

	public Texture2D decompile;

	public Texture2D loadingArtwork;

	public Shader loadingWordmarkShader;
}
