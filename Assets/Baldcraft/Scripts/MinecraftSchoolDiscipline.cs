using UnityEngine;

public sealed class MinecraftSchoolDiscipline : MonoBehaviour
{
	private MinecraftIntegrationManager manager;

	private int lastReportFrame = -1;

	public int PunishmentCount { get; private set; }

	public AudioClip LastWarning { get; private set; }

	public void EnterMode()
	{
		lastReportFrame = -1;
	}

	public bool ReportHit(MinecraftNpcHealth victim)
	{
		manager = GetComponent<MinecraftIntegrationManager>();
		if (manager == null || !manager.isMinecraftMode || manager.isCreative || manager.isSpectator || manager.isAdventure || victim == null || !victim.IsSchoolNpc || lastReportFrame == Time.frameCount)
		{
			return false;
		}
		GameControllerScript gameController = manager.GameController;
		PrincipalScript principalScript = ((gameController != null && gameController.principal != null) ? gameController.principal.GetComponent<PrincipalScript>() : null);
		if (gameController == null || !gameController.spoopMode || principalScript == null || !principalScript.isActiveAndEnabled || manager.BaldiPlayer == null)
		{
			return false;
		}
		manager.BaldiPlayer.ResetGuilt("bullying", 1f);
		lastReportFrame = Time.frameCount;
		return true;
	}

	public void RecordWarning(PrincipalScript principal)
	{
		LastWarning = principal.audNoBullying;
	}

	public void RecordDetention(PrincipalScript principal)
	{
		int punishmentCount = PunishmentCount + 1;
		PunishmentCount = punishmentCount;
	}

	public void ExitMode()
	{
		lastReportFrame = -1;
	}
}
