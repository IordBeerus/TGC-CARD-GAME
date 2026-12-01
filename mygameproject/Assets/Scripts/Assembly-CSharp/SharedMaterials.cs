using UnityEngine;

public class SharedMaterials : MonoBehaviour
{
	public Material[] MaleUpper;

	public Material[] MaleLower;

	public Material[] FemaleUpper;

	public Material[] FemaleLower;

	public Material[] Shoes;

	private int lastIndexMaleUpper;

	private int lastIndexMaleLower;

	private int lastIndexFemaleUpper;

	private int lastIndexFemaleLower;

	private int lastIndexShoes;

	public int GetLastIndexMaleUpper()
	{
		if (MaleUpper.Length == 0)
		{
			return 0;
		}
		if (lastIndexMaleUpper >= MaleUpper.Length - 1)
		{
			lastIndexMaleUpper = 0;
		}
		else
		{
			lastIndexMaleUpper++;
		}
		return lastIndexMaleUpper;
	}

	public int GetLastIndexMaleLower()
	{
		if (MaleLower.Length == 0)
		{
			return 0;
		}
		if (lastIndexMaleLower >= MaleLower.Length - 1)
		{
			lastIndexMaleLower = 0;
		}
		else
		{
			lastIndexMaleLower++;
		}
		return lastIndexMaleLower;
	}

	public int GetLastIndexFemaleUpper()
	{
		if (FemaleUpper.Length == 0)
		{
			return 0;
		}
		if (lastIndexFemaleUpper >= FemaleUpper.Length - 1)
		{
			lastIndexFemaleUpper = 0;
		}
		else
		{
			lastIndexFemaleUpper++;
		}
		return lastIndexFemaleUpper;
	}

	public int GetLastIndexFemaleLower()
	{
		if (FemaleLower.Length == 0)
		{
			return 0;
		}
		if (lastIndexFemaleLower >= FemaleLower.Length - 1)
		{
			lastIndexFemaleLower = 0;
		}
		else
		{
			lastIndexFemaleLower++;
		}
		return lastIndexFemaleLower;
	}

	public int GetLastIndexShoes()
	{
		if (Shoes.Length == 0)
		{
			return 0;
		}
		if (lastIndexShoes >= Shoes.Length - 1)
		{
			lastIndexShoes = 0;
		}
		else
		{
			lastIndexShoes++;
		}
		return lastIndexShoes;
	}
}
