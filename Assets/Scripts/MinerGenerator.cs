using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MinerGenerator : MonoBehaviour
{
    public int owned = 0;
    public double cost = 10;
    public double startingCost = 10;

    public double productionPerCycle = 1;
    public float generatorCycleTime = 2f;

    public double multiplier = 1;

    public TextMeshProUGUI ownedText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI milestoneText;

    public Slider progressBar;

    public string saveID;

    private float timer = 0f;

    private void Update()
    {
        ownedText.text = "<color=#FF9D24>Owned:</color> <color=#FFFFFF>" + owned + "</color>";
        costText.text =
    "Buy ($" +
    GameManager.Instance.FormatNumber(cost) +
    ")";

        int nextMilestone = 25;
        double nextMultiplier = 2;

        if (owned >= 25)
        {
            nextMilestone = 50;
            nextMultiplier = 3;
        }

        if (owned >= 50)
        {
            nextMilestone = 100;
            nextMultiplier = 5;
        }

        milestoneText.text =
            "Next Bonus x" +
            nextMultiplier +
            ": " +
            owned +
            "/" +
            nextMilestone;

        if (owned >= 100)
        {
            multiplier = 5;
        }
        else if (owned >= 50)
        {
            multiplier = 3000;
        }
        else if (owned >= 25)
        {
            multiplier = 2;
        }
        else
        {
            multiplier = 1;
        }

        if (owned > 0)
{
    timer += Time.deltaTime;

    progressBar.value = timer / generatorCycleTime;

    if (timer >= generatorCycleTime)
    {
        timer = 0f;

        double earned =
            owned *
            productionPerCycle *
            multiplier *
            GameManager.Instance.globalProductionBonus;

        GameManager.Instance.money += earned;
        GameManager.Instance.runEarnings += earned;
    }
}
else
{
    progressBar.value = 0;
}
    }

    public void BuyMiner()
    {
        int amountToBuy = GameManager.Instance.buyAmount;

        if (amountToBuy == -1)
        {
            while (GameManager.Instance.money >= cost)
            {
                GameManager.Instance.money -= cost;

                owned++;

                cost *= 1.15;
            }

            return;
        }

        for (int i = 0; i < amountToBuy; i++)
        {
            if (GameManager.Instance.money >= cost)
            {
                GameManager.Instance.money -= cost;

                owned++;

                cost *= 1.15;
            }
            else
            {
                break;
            }
        }
    }
}