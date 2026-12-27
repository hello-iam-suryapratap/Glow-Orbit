using System;
using UnityEngine;

[Serializable]
public class DailySpinReward
{
    public int coinAmount;
    public float weight; // Probability weight (e.g. 30 for 30%)
    public Color color;
    public string label;

    public DailySpinReward(int coins, float weight, Color color, string label)
    {
        this.coinAmount = coins;
        this.weight = weight;
        this.color = color;
        this.label = label;
    }
}
