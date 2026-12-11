public class EconomyState
{
    private EconomyConfig config;
    private ProducerConfig[] producers;
    private int[] owned;

    public double Mana { get; private set; }
    public int ProducerCount => producers.Length;

    public EconomyState(EconomyConfig config)
    {
        this.config = config;
        producers = config.producers.ToArray();
        owned = new int[producers.Length];
        Mana = config.startingMana;
    }

    public ProducerConfig GetProducer(int index) => producers[index];
    public int GetOwned(int index) => owned[index];
    public double GetCost(int index) => producers[index].GetCost(owned[index]);

    private double GetTotalGain(ProducerEffect effect)
    {
        double total = 0;

        for (int i = 0; i < producers.Length; i++)
        {
            if (producers[i].effectType == effect)
                total += owned[i] * producers[i].gainPerUnit;
        }

        return total;
    }

    public double GetManaPerSecond()
    {
        return GetTotalGain(ProducerEffect.Passive);
    }

    public double GetManaPerClick()
    {
        return config.manaPerClick + GetTotalGain(ProducerEffect.ClickPower);
    }

    public void ClickOrb()
    {
        Mana += GetManaPerClick();
    }

    public void Tick(double deltaTime)
    {
        Mana += GetManaPerSecond() * deltaTime;
    }

    public bool TryBuy(int index)
    {
        double cost = GetCost(index);

        if (Mana < cost)
            return false;

        Mana -= cost;
        owned[index]++;
        return true;
    }

    public void RefreshProducerDefinitions()
    {
        config.producers.CopyTo(producers);
    }
}
