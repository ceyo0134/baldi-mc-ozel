using System.Collections.Generic;
using UnityEngine;

public sealed class MinecraftBossBars : MonoBehaviour
{
	private Texture2D background;

	private Texture2D progress;

	private readonly Dictionary<MinecraftNpcHealth, float> shown = new Dictionary<MinecraftNpcHealth, float>();

	private void OnGUI()
	{
		MinecraftIntegrationManager component = GetComponent<MinecraftIntegrationManager>();
		if (component == null || !component.isMinecraftMode || (component.GameController != null && component.GameController.IsLearningActive))
		{
			return;
		}
		MinecraftPlayerStats component2 = GetComponent<MinecraftPlayerStats>();
		if (component2.IsDead)
		{
			return;
		}
		float num = ((component2.minecraftCanvas != null) ? (4f * component2.minecraftCanvas.scaleFactor) : 2f);
		if (background == null)
		{
			background = Resources.Load<Texture2D>("MinecraftEntities/Textures/boss_purple_background");
			progress = Resources.Load<Texture2D>("MinecraftEntities/Textures/boss_purple_progress");
		}
		float num2 = 12f * num;
		foreach (MinecraftEntityWorld.Actor visibleBoss in GetComponent<MinecraftEntityWorld>().VisibleBosses)
		{
			float num3 = ((visibleBoss.definition.id == "minecraft:wither" && visibleBoss.WitherInvulnerableTicks > 0) ? (1f - (float)visibleBoss.WitherInvulnerableTicks / 220f) : (visibleBoss.health.Health / visibleBoss.health.MaxHealth));
			if (!shown.TryGetValue(visibleBoss.health, out var value))
			{
				value = num3;
			}
			if (Event.current.type == EventType.Repaint)
			{
				value = (shown[visibleBoss.health] = Mathf.MoveTowards(value, num3, Time.unscaledDeltaTime * 10f));
			}
			float x = (float)Screen.width * 0.5f - 91f * num;
			float num5 = Mathf.Floor(Mathf.Clamp01(value) * 182f) * num;
			if (background != null)
			{
				GUI.DrawTexture(new Rect(x, num2, 182f * num, 5f * num), background);
			}
			if (progress != null && num5 > 0f)
			{
				GUI.DrawTextureWithTexCoords(new Rect(x, num2, num5, 5f * num), progress, new Rect(0f, 0f, num5 / (182f * num), 1f));
			}
			string displayName = visibleBoss.health.DisplayName;
			MinecraftGuiFont.Draw(displayName, (float)Screen.width * 0.5f - MinecraftGuiFont.Width(displayName, num) * 0.5f, num2 - 9f * num, num, Color.white);
			num2 += 19f * num;
			if (num2 >= (float)Screen.height / 3f)
			{
				break;
			}
		}
	}
}
