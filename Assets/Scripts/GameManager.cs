using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public double money = 1000000;
    public double incomePerSecond = 0;

    public double runEarnings = 0;

    public int prestigePoints = 0;
    public int totalPrestigePointsEarned = 0;

    public double globalProductionBonus = 1;

    public int buyAmount = 1;

    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI incomeText;
    public TextMeshProUGUI buyAmountText;

    public MinerGenerator[] generators;

    private void Awake()
    {
        Instance = this;

        globalProductionBonus =
            1 + (totalPrestigePointsEarned * 0.01);
    }

    private void Update()
    {
        moneyText.text = "$" + FormatNumber(money);

        incomePerSecond = 0;

        foreach (MinerGenerator generator in generators)
        {
            incomePerSecond +=
                (generator.owned *
                 generator.productionPerCycle *
                 generator.multiplier)
                / generator.generatorCycleTime;
        }

        incomeText.text =
            "Income: " + FormatNumber(incomePerSecond) + "/s";

        if (buyAmountText != null)
        {
            if (buyAmount == -1)
                buyAmountText.text = "Buy MAX";
            else
                buyAmountText.text = "Buy x" + buyAmount;
        }
    }

    public void ChangeBuyAmount()
    {
        if (buyAmount == 1)
            buyAmount = 5;
        else if (buyAmount == 5)
            buyAmount = 10;
        else if (buyAmount == 10)
            buyAmount = 25;
        else if (buyAmount == 25)
            buyAmount = -1;
        else
            buyAmount = 1;
    }

    public string FormatNumber(double number)
    {
        if (number >= 1e15)
            return (number / 1e15).ToString("F1") + "Q";

        if (number >= 1e12)
            return (number / 1e12).ToString("F1") + "T";

        if (number >= 1e9)
            return (number / 1e9).ToString("F1") + "B";

        if (number >= 1e6)
            return (number / 1e6).ToString("F1") + "M";

        if (number >= 1e3)
            return (number / 1e3).ToString("F1") + "K";

        return number.ToString("F0");
    }
}