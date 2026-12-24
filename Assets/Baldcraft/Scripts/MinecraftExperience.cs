using System;
using UnityEngine;

public class MinecraftExperience : MonoBehaviour
{
	[SerializeField]
	private int level;

	[SerializeField]
	private int total;

	[SerializeField]
	private float progress;

	[SerializeField]
	private int score;

	public int Score => score;

	public int Level => level;

	public int Total => total;

	public float Progress => progress;

	public int Points => Mathf.FloorToInt(progress * (float)CostForLevel(level));

	public void ResetScore()
	{
		score = 0;
	}

	public static int CostForLevel(int value)
	{
		long val = ((value >= 30) ? (112 + ((long)value - 30L) * 9) : ((value >= 15) ? (37 + ((long)value - 15L) * 5) : (7 + (long)value * 2L)));
		return (int)Math.Max(1L, Math.Min(2147483647L, val));
	}

	public void AddPoints(int value)
	{
		score += value;
		progress += (float)value / (float)CostForLevel(level);
		total = (int)Math.Max(0L, Math.Min(2147483647L, (long)total + (long)value));
		while (progress < 0f)
		{
			float num = progress * (float)CostForLevel(level);
			if (level > 0)
			{
				AddLevels(-1);
				progress = 1f + num / (float)CostForLevel(level);
			}
			else
			{
				AddLevels(-1);
				progress = 0f;
			}
		}
		while (progress >= 1f)
		{
			progress = (progress - 1f) * (float)CostForLevel(level);
			if (level == int.MaxValue)
			{
				progress = 0f;
				break;
			}
			AddLevels(1);
			progress /= CostForLevel(level);
		}
	}

	public void AddLevels(int amount)
	{
		long num = (long)level + (long)amount;
		if (num < 0)
		{
			level = (total = 0);
			progress = 0f;
		}
		else
		{
			level = (int)Math.Min(2147483647L, num);
		}
	}

	public bool SetPoints(int value)
	{
		if (value < 0 || value >= CostForLevel(level))
		{
			return false;
		}
		progress = (float)value / (float)CostForLevel(level);
		return true;
	}

	public void SetLevels(int value)
	{
		level = Math.Max(0, value);
	}

	public void Clear()
	{
		level = (total = 0);
		progress = 0f;
	}
}
