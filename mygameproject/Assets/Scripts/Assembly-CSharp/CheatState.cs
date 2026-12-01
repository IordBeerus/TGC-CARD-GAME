using UnityEngine;

public static class CheatState
{
	public static bool ForceFoil;

	public static bool ForceFullArt;

	public static bool ForceGhostDestiny;

	public static bool ForceSmelly;

	public static bool ExactChange;

	public static bool InstantGrading;

	public static bool InstantCheckout;

	public static int ForcedCardGrade;

	public static float SellPriceMultiplier = 1f;

	public static float CustomerSpawnMultiplier = 1f;

	public static float CustomerMoneyMultiplier = 1f;

	public static float GameSpeed = 1f;

	public static float PacksOpenedMultiplier = 1f;

	public static float CustomersPlayedMultiplier = 1f;

	public static float SmellyCleanedMultiplier = 1f;

	public static float GemMintMultiplier = 1f;

	public static int Mul(float multiplier)
	{
		return Mathf.Max(1, Mathf.RoundToInt(multiplier));
	}
}
