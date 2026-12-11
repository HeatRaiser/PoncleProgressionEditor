public class ProducerResult
{
    public int firstPurchaseSecond = -1;
    public int owned;
}

public static class ProgressionSimulator
{
    public static ProducerResult[] Run(EconomyConfig config, int durationSeconds, int clicksPerSecond)
    {
        EconomyState state = new EconomyState(config);

        var results = new ProducerResult[state.ProducerCount];

        for (int i = 0; i < results.Length; i++)
            results[i] = new ProducerResult();

        for (int second = 1; second <= durationSeconds; second++)
        {
            state.Tick(1);

            for (int click = 0; click < clicksPerSecond; click++)
                state.ClickOrb();

            int target = FindBestPurchase(state, clicksPerSecond);

            if (target < 0 || !state.TryBuy(target))
                continue;

            if (results[target].firstPurchaseSecond == -1)
                results[target].firstPurchaseSecond = second;

            results[target].owned = state.GetOwned(target);
        }

        return results;
    }

    // The simulated player will always buy the producer that gives the best mana per second per cost ratio
    private static int FindBestPurchase(EconomyState state, int clicksPerSecond)
    {
        int bestIndex = -1;
        double bestValue = 0;

        for (int i = 0; i < state.ProducerCount; i++)
        {
            ProducerConfig producer = state.GetProducer(i);

            double addedManaPerSecond = producer.gainPerUnit;

            if (producer.effectType == ProducerEffect.ClickPower)
                addedManaPerSecond *= clicksPerSecond;

            double value = addedManaPerSecond / state.GetCost(i);

            if (value > bestValue)
            {
                bestValue = value;
                bestIndex = i;
            }
        }

        return bestIndex;
    }
}
