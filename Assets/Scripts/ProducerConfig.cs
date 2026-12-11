using System;
using UnityEngine;

public enum ProducerEffect
{
    Passive,
    ClickPower
}

[Serializable]
public class ProducerConfig
{
    public string producerName;
    public Sprite icon;
    public double baseCost = 10;
    public double costMultiplier = 1.15;
    public double gainPerUnit = 0.5;
    public ProducerEffect effectType = ProducerEffect.Passive;

    public double GetCost(int owned)
    {
        return Math.Ceiling(baseCost * Math.Pow(costMultiplier, owned));
    }
}
