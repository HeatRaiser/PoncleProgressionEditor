using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Producer : MonoBehaviour
{
    [SerializeField] private Button buyButton;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI productionText;
    [SerializeField] private TextMeshProUGUI ownedText;
    [SerializeField] private Image iconImage;

    public void Initialize(ProducerConfig producer, Action onBuy)
    {
        ShowDefinition(producer);

        buyButton.onClick.AddListener(() => onBuy());
    }

    public void ShowPurchase(int owned, double cost)
    {
        ownedText.text = $"x{owned}";
        costText.text = $"{cost} Mana";
    }

    public void SetAffordable(bool affordable)
    {
        buyButton.interactable = affordable;
    }

    public void ShowDefinition(ProducerConfig producer)
    {
        nameText.text = producer.producerName;
        iconImage.sprite = producer.icon;

        string unit = producer.effectType == ProducerEffect.ClickPower ? "Mana/click" : "Mana/s";
        double gain = Math.Round(producer.gainPerUnit, 2);

        productionText.text = $"+ {gain} {unit}";
    }
}
