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
    [Min(1)] public double baseCost = 10;
    [Min(1)] public double costMultiplier = 1.15;
    [Min(0)] public double gainPerUnit = 0.5;
    public ProducerEffect effectType = ProducerEffect.Passive;

    public double GetCost(int owned)
    {
        return Math.Ceiling(baseCost * Math.Pow(costMultiplier, owned));
    }
}
