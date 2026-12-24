using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MinecraftStandaloneSmoke : MonoBehaviour
{
	[Serializable]
	private sealed class Report
	{
		public string unity;

		public string platform;

		public bool success;

		public string[] checks;

		public string[] errors;
	}

	private readonly List<string> checks = new List<string>();

	private readonly List<string> errors = new List<string>();

	private string reportPath;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (!Application.isEditor)
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (commandLineArgs.Contains("--minecraft-smoke-test"))
			{
				Application.runInBackground = true;
				GameObject obj = new GameObject("Standalone Minecraft verification");
				UnityEngine.Object.DontDestroyOnLoad(obj);
				MinecraftStandaloneSmoke minecraftStandaloneSmoke = obj.AddComponent<MinecraftStandaloneSmoke>();
				int num = Array.IndexOf(commandLineArgs, "--smoke-report");
				minecraftStandaloneSmoke.reportPath = ((num >= 0 && num + 1 < commandLineArgs.Length) ? commandLineArgs[num + 1] : Path.Combine(Application.persistentDataPath, "minecraft-smoke.json"));
				Application.logMessageReceived += minecraftStandaloneSmoke.OnLog;
				minecraftStandaloneSmoke.StartCoroutine(minecraftStandaloneSmoke.Supervise());
			}
		}
	}

	private void OnLog(string message, string trace, LogType type)
	{
		if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert || (message.Contains("referenced script") && message.Contains("missing")))
		{
			errors.Add(message + "\n" + trace);
		}
	}

	private void Check(bool value, string label)
	{
		if (!value)
		{
			throw new Exception("FAILED: " + label);
		}
		checks.Add("PASS: " + label);
	}

	private IEnumerator Supervise()
	{
		IEnumerator routine = Run();
		while (true)
		{
			bool flag = false;
			object obj = null;
			try
			{
				flag = routine.MoveNext();
				if (flag)
				{
					obj = routine.Current;
				}
			}
			catch (Exception ex)
			{
				errors.Add(ex.ToString());
			}
			if (!flag)
			{
				break;
			}
			yield return obj;
		}
		Report report = new Report
		{
			unity = Application.unityVersion,
			platform = Application.platform.ToString(),
			success = (errors.Count == 0),
			checks = checks.ToArray(),
			errors = errors.ToArray()
		};
		Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
		File.WriteAllText(reportPath, JsonUtility.ToJson(report, prettyPrint: true));
		Application.logMessageReceived -= OnLog;
		Application.Quit((!report.success) ? 1 : 0);
	}

	private IEnumerator Run()
	{
		yield return SceneManager.LoadSceneAsync("School");
		yield return null;
		yield return null;
		MinecraftIntegrationManager j = MinecraftIntegrationManager.Instance;
		Check(j != null && j.minecraftController != null, "standalone School initializes the Minecraft integration");
		GameControllerScript gc = j.GameController;
		MinecraftInventory inventory = j.GetComponent<MinecraftInventory>();
		MinecraftPlayerStats stats = j.GetComponent<MinecraftPlayerStats>();
		MinecraftBlockWorld world = j.GetComponent<MinecraftBlockWorld>();
		MinecraftEntityWorld component = j.GetComponent<MinecraftEntityWorld>();
		Check(UnityEngine.Object.FindObjectsOfType<NavMeshAgentRay>(includeInactive: true).Length != 0, "serialized NPC helper component is present in the player build");
		Check(Camera.allCameras.Count((Camera c) => c.isActiveAndEnabled && c.CompareTag("MainCamera")) == 1, "startup has one active tagged gameplay camera");
		Transform hud = Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault((Transform t) => t.gameObject.scene.name == "School" && t.name == "Hud");
		int nativeCount = gc.notebooks;
		Vector3 nativePosition = j.transform.position;
		j.SetMinecraftMode(value: true);
		j.SetGameMode("creative");
		inventory.SetSlot(0, new MinecraftItemStack("minecraft:diamond_sword"));
		inventory.SetSlot(40, new MinecraftItemStack("minecraft:shield"));
		inventory.selected = 0;
		stats.naturalRegeneration = false;
		stats.health = 15f;
		gc.CollectNotebook();
		gc.CollectNotebook();
		GameObject zombie = component.Summon("minecraft:zombie", j.transform.position + Vector3.forward * 10f);
		MinecraftNpcHealth component2 = zombie.GetComponent<MinecraftNpcHealth>();
		Vector3Int cell = new Vector3Int(8000, 0, 8000);
		Check(world.Place(cell, "minecraft:stone"), "standalone source block mesh/material can be placed");
		Check(zombie.GetComponentsInChildren<Renderer>().Length != 0 && component2.IsAvailable, "standalone summon loads source mob model and living state");
		Check(MinecraftAudio.HasEvent("item.totem.use") && MinecraftAudio.PlayAt("item.totem.use", j.transform.position), "standalone sound assets load and play");
		string[] array = new string[3] { "MinecraftBlock", "MinecraftHeldItem", "MinecraftTotemOverlay" };
		foreach (string text in array)
		{
			Shader shader = Resources.Load<Shader>(text);
			Check(shader != null && shader.isSupported, "standalone includes supported " + text + " shader");
		}
		yield return null;
		for (int i = 0; i < 12; i++)
		{
			j.SetMinecraftMode(value: false);
			yield return null;
			Check(gc.notebooks == nativeCount && Vector3.Distance(j.transform.position, nativePosition) < 0.05f, "Baldi universe restores its own progress and position on switch " + i);
			Check(!zombie.activeInHierarchy && !world.BlockAt(cell).gameObject.activeInHierarchy, "Baldi universe hides Minecraft entities and building on switch " + i);
			j.SetMinecraftMode(value: true);
			yield return null;
			Check(gc.notebooks == nativeCount + 2 && inventory.GetSlot(0).id == "minecraft:diamond_sword" && Mathf.Abs(stats.health - 15f) < 0.01f, "Minecraft universe retains its own progress, inventory and health on switch " + i);
			Check(zombie.activeInHierarchy && world.BlockAt(cell).gameObject.activeInHierarchy, "Minecraft universe restores its entities and blocks on switch " + i);
			Check(Camera.allCameras.Count((Camera c) => c.isActiveAndEnabled && c.CompareTag("MainCamera")) == 1, "mode switch leaves one tagged gameplay camera " + i);
		}
		NotebookScript notebookScript = UnityEngine.Object.FindObjectsOfType<NotebookScript>().First((NotebookScript n) => n.up);
		Collider component3 = notebookScript.GetComponent<Collider>();
		Check(component3.Raycast(new Ray(component3.bounds.center + Vector3.back * 10f, Vector3.forward), out var hitInfo, 20f) && notebookScript.TryCollect(hitInfo), "built player can collect one targeted notebook");
		yield return null;
		yield return null;
		MathGameScript[] array2 = UnityEngine.Object.FindObjectsOfType<MathGameScript>();
		Check(array2.Length == 1 && gc.IsLearningActive, "built player opens exactly one math game");
		Check(hud == null || !hud.gameObject.activeInHierarchy, "native gameplay HUD is hidden during the math game");
		Check(stats.minecraftCanvas == null || !stats.minecraftCanvas.gameObject.activeInHierarchy, "Minecraft gameplay canvas is hidden during the math game");
		gc.DeactivateLearningGame(array2[0].gameObject);
		yield return null;
		yield return null;
		Check(!gc.IsLearningActive && Time.timeScale == 1f, "math-game closure resumes the built world");
		j.SetGameMode("survival");
		MinecraftCommandRules.SetBool("keep_inventory", value: true);
		inventory.SetSlot(40, new MinecraftItemStack());
		stats.health = 1f;
		MinecraftDeathMessageContext.Record("arrow", "Skeleton");
		stats.DamageByType(1000f, "arrow");
		Check(stats.IsDead && stats.DeathMessage.Contains("was shot by Skeleton"), "standalone death screen retains the actual projectile attacker");
		yield return new WaitForSecondsRealtime(1.1f);
		Check(stats.DeathScreen.ButtonsActive && Time.timeScale == 1f && Cursor.lockState != CursorLockMode.Locked, "standalone death menu unlocks after twenty ticks without pausing simulation");
		yield return new WaitForEndOfFrame();
		Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
		ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(reportPath), "standalone-death.png"));
		yield return new WaitForSecondsRealtime(0.2f);
		stats.Respawn();
		yield return null;
		Check(!stats.IsDead && stats.health == stats.maxHealth, "standalone respawn restores a living player");
		j.SetGameMode("survival");
		inventory.SetSlot(40, new MinecraftItemStack("minecraft:totem_of_undying"));
		stats.health = 1f;
		stats.DamageByType(100f, "minecraft:mob_attack", j.transform.position + Vector3.forward * 2f, livingNonPlayerSource: true);
		Check(!stats.IsDead && inventory.GetSlot(40).IsEmpty && j.GetComponent<MinecraftTotemPresentation>().IsActive, "standalone lethal hit consumes a totem and plays its revival animation");
		yield return new WaitForEndOfFrame();
		ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(reportPath), "standalone-smoke.png"));
		yield return new WaitForSecondsRealtime(0.2f);
		Check(errors.Count == 0, "standalone run finishes without runtime errors or missing scripts");
	}
}
