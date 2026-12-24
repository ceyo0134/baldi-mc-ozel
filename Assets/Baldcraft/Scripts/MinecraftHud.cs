using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinecraftHud : MonoBehaviour
{
	private MinecraftPlayerStats stats;

	private MinecraftPlayerController motor;

	private MinecraftIntegrationManager manager;

	private Image crosshair;

	private readonly Image[] air = new Image[10];

	private readonly Image[] armor = new Image[10];

	private readonly RawImage[] items = new RawImage[10];

	private MinecraftInventory inventory;

	private MinecraftExperience experience;

	private MinecraftCombat combat;

	private Image experienceBack;

	private Image experienceFill;

	private Image attackBack;

	private Image attackFill;

	private Image offhandBack;

	private Sprite jumpBack;

	private Sprite jumpProgress;

	private Sprite jumpCooldown;

	private Sprite experienceBackground;

	private Sprite experienceProgress;

	private Sprite vehicleEmpty;

	private Sprite vehicleFull;

	private Sprite vehicleHalf;

	private readonly List<Image> vehicleHearts = new List<Image>();

	private readonly List<Image> vehicleHeartContainers = new List<Image>();

	private readonly List<Image> extraHearts = new List<Image>();

	private readonly List<Image> extraHeartBackgrounds = new List<Image>();

	private Sprite airFull;

	private Sprite airBurst;

	private Sprite airEmpty;

	private Sprite armorFull;

	private Sprite armorHalf;

	private Sprite armorEmpty;

	private bool built;

	private Material crosshairMaterial;

	private Vector2 hudOrigin;

	private Vector2 lastCanvasSize;

	private float lastCanvasScale;

	private static Vector2 CanvasSize(Canvas canvas)
	{
		RectTransform rectTransform = canvas.transform as RectTransform;
		if (!(rectTransform != null) || !(rectTransform.rect.width > 0f) || !(rectTransform.rect.height > 0f))
		{
			return new Vector2(Screen.width, Screen.height) / Mathf.Max(0.0001f, canvas.scaleFactor);
		}
		return rectTransform.rect.size;
	}

	private static Vector2 GuiOrigin(Canvas canvas)
	{
		Vector2 vector = CanvasSize(canvas) / 4f;
		return new Vector2((Mathf.Floor(Mathf.Ceil(vector.x) / 2f) - vector.x / 2f) * 4f, (vector.y - Mathf.Ceil(vector.y)) * 4f);
	}

	private static void LayoutRect(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
	{
		if (!(rect == null))
		{
			Vector2 anchorMin = (rect.anchorMax = anchor);
			rect.anchorMin = anchorMin;
			rect.pivot = pivot;
			rect.anchoredPosition = position;
			rect.sizeDelta = size;
		}
	}

	public static void ApplyPlayerBarLayout(MinecraftPlayerStats player)
	{
		if (player == null || player.minecraftCanvas == null)
		{
			return;
		}
		Transform transform = player.minecraftCanvas.transform;
		Vector2 vector = GuiOrigin(player.minecraftCanvas);
		RectTransform rectTransform = transform.Find("HealthBar") as RectTransform;
		RectTransform rectTransform2 = transform.Find("HungerBar") as RectTransform;
		LayoutRect(rectTransform, new Vector2(0.5f, 0f), Vector2.zero, vector + new Vector2(-364f, 120f), new Vector2(324f, 36f));
		LayoutRect(rectTransform2, new Vector2(0.5f, 0f), new Vector2(1f, 0f), vector + new Vector2(364f, 120f), new Vector2(324f, 36f));
		if (rectTransform != null && (player.heartBgImages == null || player.heartBgImages.Length != 10))
		{
			player.heartBgImages = new Image[10];
		}
		for (int i = 0; i < 10; i++)
		{
			RectTransform rectTransform3 = ((rectTransform != null) ? (rectTransform.Find("HeartBg_" + i) as RectTransform) : null);
			RectTransform rectTransform4 = ((rectTransform2 != null) ? (rectTransform2.Find("FoodBg_" + i) as RectTransform) : null);
			LayoutRect(rectTransform3, Vector2.zero, Vector2.zero, new Vector2(i * 32, 0f), Vector2.one * 36f);
			LayoutRect(rectTransform4, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-i * 32, 0f), Vector2.one * 36f);
			if (rectTransform3 != null)
			{
				player.heartBgImages[i] = rectTransform3.GetComponent<Image>();
			}
			Image image = ((player.heartImages != null && i < player.heartImages.Length) ? player.heartImages[i] : null);
			Image image2 = ((player.hungerImages != null && i < player.hungerImages.Length) ? player.hungerImages[i] : null);
			if (image != null && image.transform.parent == rectTransform3)
			{
				LayoutRect(image.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.one * 36f);
			}
			if (image2 != null && image2.transform.parent == rectTransform4)
			{
				LayoutRect(image2.rectTransform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.one * 36f);
			}
		}
		LayoutRect(transform.Find("Hotbar") as RectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), vector, new Vector2(728f, 88f));
		if (player.hotbarSelectionRect != null)
		{
			LayoutRect(player.hotbarSelectionRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-320 + player.selectedSlot * 80, 2f), new Vector2(96f, 92f));
		}
	}

	private void RefreshLayout()
	{
		Vector2 vector = CanvasSize(stats.minecraftCanvas);
		float scaleFactor = stats.minecraftCanvas.scaleFactor;
		if (built && vector == lastCanvasSize && Mathf.Approximately(scaleFactor, lastCanvasScale))
		{
			return;
		}
		lastCanvasSize = vector;
		lastCanvasScale = scaleFactor;
		hudOrigin = GuiOrigin(stats.minecraftCanvas);
		ApplyPlayerBarLayout(stats);
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i] != null)
			{
				items[i].rectTransform.anchoredPosition = hudOrigin + new Vector2((i == 9) ? (-436) : (-320 + i * 80), 44f);
			}
		}
		if (offhandBack != null)
		{
			offhandBack.rectTransform.anchoredPosition = hudOrigin + new Vector2(-422f, 44f);
		}
		if (experienceBack != null)
		{
			experienceBack.rectTransform.anchoredPosition = hudOrigin + new Vector2(0f, 106f);
		}
		if (experienceFill != null)
		{
			experienceFill.rectTransform.anchoredPosition = hudOrigin + new Vector2(0f, 106f);
		}
	}

	private Sprite Load(string name)
	{
		Texture2D texture2D = Resources.Load<Texture2D>("MinecraftHUD/" + name);
		if (!(texture2D == null))
		{
			return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 1f);
		}
		return null;
	}

	private Image Icon(string name, Vector2 anchor, Vector2 position, float size)
	{
		GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		obj.transform.SetParent(stats.minecraftCanvas.transform, worldPositionStays: false);
		RectTransform component = obj.GetComponent<RectTransform>();
		Vector2 anchorMin = (component.anchorMax = anchor);
		component.anchorMin = anchorMin;
		component.anchoredPosition = position;
		component.sizeDelta = Vector2.one * size;
		Image component2 = obj.GetComponent<Image>();
		component2.raycastTarget = false;
		return component2;
	}

	private void Start()
	{
		stats = GetComponent<MinecraftPlayerStats>();
		motor = GetComponent<MinecraftPlayerController>();
		manager = GetComponent<MinecraftIntegrationManager>();
		inventory = GetComponent<MinecraftInventory>();
		experience = GetComponent<MinecraftExperience>();
		combat = GetComponent<MinecraftCombat>();
	}

	private void Build()
	{
		if (!(stats.minecraftCanvas == null))
		{
			RefreshLayout();
			crosshair = Icon("Crosshair", new Vector2(0.5f, 0.5f), Vector2.zero, 60f);
			crosshair.sprite = Load("crosshair");
			Shader shader = Resources.Load<Shader>("MinecraftCrosshair");
			if (shader != null)
			{
				crosshairMaterial = new Material(shader);
				crosshair.material = crosshairMaterial;
			}
			airFull = Load("air");
			airBurst = Load("air_bursting");
			airEmpty = Load("air_empty");
			armorFull = Load("armor_full");
			armorHalf = Load("armor_half");
			armorEmpty = Load("armor_empty");
			for (int i = 0; i < 10; i++)
			{
				air[i] = Icon("Air" + i, new Vector2(0.5f, 0f), hudOrigin + new Vector2(346 - i * 32, 178f), 36f);
				armor[i] = Icon("Armor" + i, new Vector2(0.5f, 0f), hudOrigin + new Vector2(-346 + i * 32, 178f), 36f);
			}
			for (int j = 0; j < items.Length; j++)
			{
				GameObject gameObject = new GameObject("SchoolItem" + j, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
				gameObject.transform.SetParent(stats.minecraftCanvas.transform, worldPositionStays: false);
				RectTransform component = gameObject.GetComponent<RectTransform>();
				Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0f));
				component.anchorMin = anchorMin;
				component.anchoredPosition = hudOrigin + new Vector2((j == 9) ? (-436) : (-320 + j * 80), 44f);
				component.sizeDelta = Vector2.one * 64f;
				items[j] = gameObject.GetComponent<RawImage>();
				items[j].raycastTarget = false;
			}
			offhandBack = Icon("OffhandBackground", new Vector2(0.5f, 0f), hudOrigin + new Vector2(-422f, 44f), 96f);
			offhandBack.rectTransform.sizeDelta = new Vector2(116f, 96f);
			offhandBack.sprite = Load("hotbar_offhand_left");
			offhandBack.transform.SetAsFirstSibling();
			experienceBack = Icon("ExperienceBackground", new Vector2(0.5f, 0f), hudOrigin + new Vector2(0f, 106f), 20f);
			experienceBack.rectTransform.sizeDelta = new Vector2(728f, 20f);
			experienceBack.sprite = (experienceBackground = Load("experience_bar_background"));
			experienceFill = Icon("ExperienceProgress", new Vector2(0.5f, 0f), hudOrigin + new Vector2(0f, 106f), 20f);
			experienceFill.rectTransform.sizeDelta = new Vector2(728f, 20f);
			experienceFill.sprite = (experienceProgress = Load("experience_bar_progress"));
			jumpBack = Load("jump_bar_background");
			jumpProgress = Load("jump_bar_progress");
			jumpCooldown = Load("jump_bar_cooldown");
			vehicleEmpty = Load("vehicle_container");
			vehicleFull = Load("vehicle_full");
			vehicleHalf = Load("vehicle_half");
			experienceFill.type = Image.Type.Filled;
			experienceFill.fillMethod = Image.FillMethod.Horizontal;
			attackBack = Icon("AttackBackground", new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), 64f);
			attackBack.sprite = Load("crosshair_attack_indicator_background");
			attackBack.rectTransform.sizeDelta = new Vector2(64f, 16f);
			attackFill = Icon("AttackProgress", new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), 64f);
			attackFill.sprite = Load("crosshair_attack_indicator_progress");
			attackFill.type = Image.Type.Filled;
			attackFill.fillMethod = Image.FillMethod.Horizontal;
			attackFill.rectTransform.sizeDelta = new Vector2(64f, 16f);
			built = true;
		}
	}

	private void OnDestroy()
	{
		if (crosshairMaterial != null)
		{
			Object.Destroy(crosshairMaterial);
		}
	}

	private void LateUpdate()
	{
		if (stats == null || manager == null || (manager.GameController != null && manager.GameController.IsLearningActive))
		{
			return;
		}
		if (!built)
		{
			Build();
		}
		if (!built || !manager.isMinecraftMode)
		{
			return;
		}
		RefreshLayout();
		MinecraftCamera component = manager.minecraftCamera.GetComponent<MinecraftCamera>();
		crosshair.enabled = !manager.InputBlocked && component.currentPerspective == MinecraftCamera.CameraPerspective.FirstPerson;
		bool flag = !manager.isCreative && !manager.isSpectator;
		int num = Mathf.CeilToInt((float)(stats.air - 2) * 10f / 300f);
		int num2 = Mathf.CeilToInt((float)stats.air * 10f / 300f) - num;
		for (int i = 0; i < 10; i++)
		{
			air[i].enabled = flag && (motor.HeadUnderwater || stats.air < 300);
			air[i].sprite = ((i < num) ? airFull : ((i < num + num2) ? airBurst : airEmpty));
			armor[i].enabled = flag && stats.armor > 0f;
			armor[i].sprite = ((stats.armor >= (float)((i + 1) * 2)) ? armorFull : ((stats.armor > (float)(i * 2)) ? armorHalf : armorEmpty));
		}
		if (inventory == null)
		{
			inventory = GetComponent<MinecraftInventory>();
		}
		for (int j = 0; j < items.Length; j++)
		{
			MinecraftItemStack minecraftItemStack = ((inventory != null) ? inventory.GetSlot((j == 9) ? 40 : j) : null);
			items[j].enabled = !manager.isSpectator && minecraftItemStack != null && !minecraftItemStack.IsEmpty;
			if (items[j].enabled)
			{
				items[j].texture = MinecraftItemRegistry.RequestGuiIcon(minecraftItemStack);
			}
		}
		offhandBack.enabled = items[9].enabled;
		MinecraftEntityWorld component2 = GetComponent<MinecraftEntityWorld>();
		bool flag2 = component2 != null && component2.AnimalCanJump;
		Image image = experienceBack;
		bool flag4 = (experienceFill.enabled = flag2 || flag);
		image.enabled = flag4;
		experienceBack.sprite = (flag2 ? jumpBack : experienceBackground);
		experienceFill.sprite = ((!flag2) ? experienceProgress : ((component2.AnimalJumpCooldown > 0) ? jumpCooldown : jumpProgress));
		experienceFill.fillAmount = ((!flag2) ? ((experience != null) ? experience.Progress : 0f) : ((component2.AnimalJumpCooldown > 0) ? 1f : (Mathf.Floor(component2.AnimalJumpScale * 182f) / 182f)));
		UpdateVehicleHearts(component2, flag);
		Image image2 = attackBack;
		flag4 = (attackFill.enabled = flag && crosshair.enabled && combat != null && combat.AttackStrength < 1f);
		image2.enabled = flag4;
		attackFill.fillAmount = ((combat != null) ? MinecraftCombatRules.AttackStrength(combat.AttackTicks, combat.AttackSpeed, 0f) : 1f);
		UpdateAdditionalHearts(flag);
		Transform transform = stats.minecraftCanvas.transform.Find("Hotbar");
		if (transform != null)
		{
			transform.gameObject.SetActive(!manager.isSpectator);
		}
	}

	private void UpdateVehicleHearts(MinecraftEntityWorld world, bool survival)
	{
		MinecraftNpcHealth minecraftNpcHealth = ((world != null) ? world.PlayerVehicleHealth : null);
		int num = ((minecraftNpcHealth != null && !manager.isSpectator) ? Mathf.Min(30, (int)(minecraftNpcHealth.MaxHealth + 0.5f) / 2) : 0);
		int num2 = ((minecraftNpcHealth != null) ? Mathf.CeilToInt(minecraftNpcHealth.Health) : 0);
		int num3 = Mathf.CeilToInt((float)num / 10f);
		Transform transform = stats.minecraftCanvas.transform.Find("HungerBar");
		if (transform != null)
		{
			transform.gameObject.SetActive(survival && num == 0);
		}
		for (int i = 0; i < air.Length; i++)
		{
			air[i].rectTransform.anchoredPosition = hudOrigin + new Vector2(346 - i * 32, 178 + Mathf.Max(0, num3 - 1) * 40);
		}
		while (vehicleHearts.Count < num)
		{
			vehicleHeartContainers.Add(Icon("VehicleHeartContainer", new Vector2(0.5f, 0f), Vector2.zero, 36f));
			vehicleHearts.Add(Icon("VehicleHeart", new Vector2(0.5f, 0f), Vector2.zero, 36f));
		}
		for (int j = 0; j < vehicleHearts.Count; j++)
		{
			Image image = vehicleHeartContainers[j];
			Image image2 = vehicleHearts[j];
			Vector2 vector = hudOrigin + new Vector2(346 - j % 10 * 32, 138 + j / 10 * 40);
			RectTransform rectTransform = image.rectTransform;
			Vector2 anchoredPosition = (image2.rectTransform.anchoredPosition = vector);
			rectTransform.anchoredPosition = anchoredPosition;
			image.sprite = vehicleEmpty;
			image.enabled = j < num;
			int num4 = num2 - j * 2;
			image2.enabled = j < num && num4 > 0;
			image2.sprite = ((num4 >= 2) ? vehicleFull : vehicleHalf);
		}
	}

	private void UpdateAdditionalHearts(bool survival)
	{
		float num = Mathf.Max(stats.maxHealth, Mathf.CeilToInt(stats.health));
		int num2 = Mathf.CeilToInt(num / 2f);
		int num3 = Mathf.CeilToInt(stats.absorption);
		int num4 = num2 + Mathf.CeilToInt((float)num3 / 2f);
		int num5 = Mathf.CeilToInt(stats.health);
		int num6 = Mathf.Max(1, Mathf.CeilToInt((num + (float)num3) / 20f));
		int num7 = Mathf.Max(10 - (num6 - 2), 3) * 4;
		for (int i = 0; i < armor.Length; i++)
		{
			armor[i].rectTransform.anchoredPosition = hudOrigin + new Vector2(-346 + i * 32, 178 + (num6 - 1) * num7);
		}
		while (extraHearts.Count < Mathf.Max(0, num4 - 10))
		{
			Transform transform = ((extraHeartBackgrounds.Count > 0) ? extraHeartBackgrounds[extraHeartBackgrounds.Count - 1].transform : stats.minecraftCanvas.transform.Find("HealthBar"));
			int num8 = ((transform != null) ? transform.GetSiblingIndex() : stats.minecraftCanvas.transform.childCount);
			Image image = Icon("AdditionalHeartBackground", new Vector2(0.5f, 0f), Vector2.zero, 36f);
			Image image2 = Icon("AdditionalHeart", new Vector2(0.5f, 0f), Vector2.zero, 36f);
			image.transform.SetSiblingIndex(num8);
			image2.transform.SetSiblingIndex(num8 + 1);
			extraHeartBackgrounds.Add(image);
			extraHearts.Add(image2);
		}
		Sprite heartBackgroundSprite = stats.HeartBackgroundSprite;
		Sprite heartFullSprite = stats.HeartFullSprite;
		Sprite heartHalfSprite = stats.HeartHalfSprite;
		Sprite absorptionFullSprite = stats.AbsorptionFullSprite;
		Sprite absorptionHalfSprite = stats.AbsorptionHalfSprite;
		for (int j = 0; j < extraHearts.Count; j++)
		{
			int num9 = j + 10;
			Image image3 = extraHearts[j];
			Image image4 = extraHeartBackgrounds[j];
			bool flag = survival && num9 < num4;
			Vector2 vector = hudOrigin + new Vector2(-346 + num9 % 10 * 32, 138 + num9 / 10 * num7);
			RectTransform rectTransform = image3.rectTransform;
			Vector2 anchoredPosition = (image4.rectTransform.anchoredPosition = vector);
			rectTransform.anchoredPosition = anchoredPosition;
			image4.enabled = flag;
			image4.sprite = heartBackgroundSprite;
			int num10 = ((num9 < num2) ? (num5 - 2 * num9) : (num3 - 2 * (num9 - num2)));
			image3.enabled = flag && num10 > 0;
			image3.sprite = ((num9 < num2) ? ((num10 >= 2) ? heartFullSprite : heartHalfSprite) : ((num10 >= 2) ? absorptionFullSprite : absorptionHalfSprite));
			image3.color = Color.white;
		}
	}

	private void OnGUI()
	{
		if (!built || manager == null || !manager.isMinecraftMode || inventory == null || stats == null || stats.minecraftCanvas == null || !stats.minecraftCanvas.isActiveAndEnabled || stats.IsDead || manager.WorldPaused)
		{
			return;
		}
		MinecraftSigns component = GetComponent<MinecraftSigns>();
		bool flag = ((object)component != null && component.IsEditing) || (GetComponent<MinecraftCommandBlockEntities>()?.IsEditing ?? false);
		if (!flag)
		{
			MinecraftInventoryUI component2 = GetComponent<MinecraftInventoryUI>();
			if (!inventory.IsOpen || (component2 != null && component2.PlayerInventoryLayout && !component2.ShowsActiveEffects))
			{
				MinecraftEffectDisplay.DrawHud(GetComponent<MinecraftPlayerEffects>());
			}
		}
		if (manager.isSpectator || inventory.IsOpen || flag)
		{
			return;
		}
		float num = 4f * stats.minecraftCanvas.scaleFactor;
		for (int i = 0; i < items.Length; i++)
		{
			MinecraftItemStack slot = inventory.GetSlot((i == 9) ? 40 : i);
			if (!slot.IsEmpty)
			{
				Vector2 vector = RectTransformUtility.WorldToScreenPoint(null, items[i].rectTransform.position);
				float x = vector.x;
				float num2 = (float)Screen.height - vector.y;
				if (slot.MaxDamage > 0 && slot.damage > 0)
				{
					float num3 = Mathf.Clamp01(1f - (float)slot.damage / (float)slot.MaxDamage);
					Color color = GUI.color;
					GUI.color = Color.black;
					GUI.DrawTexture(new Rect(x - 6f * num, num2 + 5f * num, 13f * num, 2f * num), Texture2D.whiteTexture);
					GUI.color = Color.HSVToRGB(num3 / 3f, 1f, 1f);
					GUI.DrawTexture(new Rect(x - 6f * num, num2 + 5f * num, Mathf.Round(13f * num3) * num, num), Texture2D.whiteTexture);
					GUI.color = color;
				}
				MinecraftInventoryUI.DrawItemCooldown(slot, new Rect(x - 8f * num, num2 - 8f * num, 16f * num, 16f * num));
				if (slot.count > 1)
				{
					string text = slot.count.ToString();
					MinecraftGuiFont.Draw(text, x + 8f * num - MinecraftGuiFont.Width(text, num), num2 + num, num, Color.white);
				}
			}
		}
		if (!manager.isCreative)
		{
			MinecraftEntityWorld component3 = GetComponent<MinecraftEntityWorld>();
			if (((object)component3 == null || !component3.AnimalCanJump) && experience != null && experience.Level > 0)
			{
				string text2 = experience.Level.ToString();
				MinecraftGuiFont.Draw(text2, ((float)Screen.width - MinecraftGuiFont.Width(text2, num)) / 2f, (float)Screen.height - 35f * num, num, new Color(0.5f, 1f, 0.13f));
			}
		}
	}
}
