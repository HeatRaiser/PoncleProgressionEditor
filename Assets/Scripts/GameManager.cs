using System;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private EconomyConfig economy;

    [Header("Mana Panel")]
    [SerializeField] private TextMeshProUGUI manaText;
    [SerializeField] private TextMeshProUGUI clickValueText;
    [SerializeField] private TextMeshProUGUI productionText;

    [Header("Shop")]
    [SerializeField] private Transform producerContainer;
    [SerializeField] private Producer producerPrefab;

    private EconomyState state;
    private Producer[] producers;
    private double displayedMana = -1;

    private void Start()
    {
        state = new EconomyState(economy);
        producers = new Producer[state.ProducerCount];

        for (int i = 0; i < producers.Length; i++)
        {
            int index = i;
            producers[i] = Instantiate(producerPrefab, producerContainer);
            producers[i].Initialize(state.GetProducer(i), () => BuyProducer(index));
            RefreshPurchaseDisplay(i);
        }

        RefreshRates();
        RefreshBalance();

        economy.OnConfigChanged += OnEconomyChanged;
    }

    private void Update()
    {
        state.Tick(Time.deltaTime);
        RefreshBalance();
    }

    public void ClickOrb()
    {
        state.ClickOrb();
        RefreshBalance();
    }

    private void OnEconomyChanged()
    {
        state.RefreshProducerDefinitions();
        RefreshRates();

        for (int i = 0; i < producers.Length; i++)
        {
            producers[i].ShowDefinition(state.GetProducer(i));
            RefreshPurchaseDisplay(i);
            producers[i].SetAffordable(state.Mana >= state.GetCost(i));
        }
    }

    private void BuyProducer(int index)
    {
        if (!state.TryBuy(index))
            return;

        RefreshPurchaseDisplay(index);
        RefreshRates();
        RefreshBalance();
    }

    private void RefreshPurchaseDisplay(int index)
    {
        producers[index].ShowPurchase(state.GetOwned(index), state.GetCost(index));
    }

    private void RefreshRates()
    {
        double clickPower = Math.Round(state.GetManaPerClick(), 2);
        double passiveIncome = Math.Round(state.GetManaPerSecond(), 2);

        clickValueText.text = $"+ {clickPower} Mana per click";
        productionText.text = $"+ {passiveIncome} Mana per second";
    }

    private void RefreshBalance()
    {
        double wholeMana = Math.Floor(state.Mana);

        if (wholeMana == displayedMana)
            return;

        displayedMana = wholeMana;
        manaText.text = $"{wholeMana} Mana";

        for (int i = 0; i < producers.Length; i++)
            producers[i].SetAffordable(state.Mana >= state.GetCost(i));
    }

    private void OnDestroy()
    {
        if (economy != null)
            economy.OnConfigChanged -= OnEconomyChanged;
    }
}
