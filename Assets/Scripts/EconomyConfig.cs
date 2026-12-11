using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Mana Clicker/Economy Config")]
public class EconomyConfig : ScriptableObject
{
    public double startingMana = 0;
    public double manaPerClick = 1;

    public event Action OnConfigChanged;

    public List<ProducerConfig> producers = new ();

    public void NotifyConfigChanged()
    {
        OnConfigChanged?.Invoke();
    }
}
