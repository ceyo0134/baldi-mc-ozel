using UnityEngine;

public sealed class MinecraftSelectedItemName : MonoBehaviour
{
	private MinecraftItemStack shown = new MinecraftItemStack();

	private MinecraftIntegrationManager manager;

	private MinecraftInventory inventory;

	private int lastTick = -1;

	private bool wasActive;

	public int RemainingTicks { get; private set; }

	public string CurrentName { get; private set; } = "";


	public float Alpha => Mathf.Min(1f, (float)RemainingTicks * 256f / 10f / 255f);

	public void TickSelection(MinecraftItemStack selected)
	{
		string text = ((selected != null && !selected.IsEmpty) ? selected.DisplayName : "");
		if (selected == null || selected.IsEmpty)
		{
			RemainingTicks = 0;
		}
		else if (shown.IsEmpty || shown.id != selected.id || CurrentName != text)
		{
			RemainingTicks = 40;
		}
		else if (RemainingTicks > 0)
		{
			int remainingTicks = RemainingTicks - 1;
			RemainingTicks = remainingTicks;
		}
		shown = ((selected != null) ? selected.Clone() : new MinecraftItemStack());
		CurrentName = text;
	}

	private void LateUpdate()
	{
		if (manager == null)
		{
			manager = GetComponent<MinecraftIntegrationManager>();
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		if (manager == null || inventory == null || !manager.isMinecraftMode)
		{
			wasActive = false;
			RemainingTicks = 0;
		}
		else
		{
			if (manager.WorldPaused)
			{
				return;
			}
			int num = ((manager.minecraftController.Simulation != null) ? manager.minecraftController.Simulation.ticks : 0);
			if (!wasActive)
			{
				wasActive = true;
				shown = new MinecraftItemStack();
				lastTick = num - 1;
			}
			int num2 = Mathf.Clamp(num - lastTick, 0, 100);
			lastTick = num;
			if (num2 == 0 && shown.id != inventory.Held.id)
			{
				TickSelection(inventory.Held);
				return;
			}
			for (int i = 0; i < num2; i++)
			{
				TickSelection(inventory.Held);
			}
		}
	}

	private void OnGUI()
	{
		if (!(manager == null) && manager.isMinecraftMode && !manager.isSpectator && RemainingTicks > 0 && !shown.IsEmpty && !inventory.IsOpen && !manager.WorldPaused && !GetComponent<MinecraftPlayerStats>().IsDead)
		{
			float num = MinecraftDeathScreen.GuiScale(Screen.width, Screen.height);
			float y = (float)Screen.height - (float)(manager.isCreative ? 45 : 59) * num;
			string text = (shown.components.ContainsKey("minecraft:custom_name") ? "§o" : "") + CurrentName;
			Color color = MinecraftCreativeCatalog.RarityColor(shown);
			color.a = Alpha;
			MinecraftGuiFont.Draw(text, ((float)Screen.width - MinecraftGuiFont.Width(text, num)) / 2f, y, num, color);
		}
	}
}
