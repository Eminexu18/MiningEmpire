using TMPro;
using UnityEngine;

public class PrestigeManager : MonoBehaviour
{
    public TextMeshProUGUI runEarningsText;
    public TextMeshProUGUI prestigeRewardText;
    public TextMeshProUGUI availablePPText;
    public TextMeshProUGUI globalBonusText;
    public UpgradeManager upgradeManager;
    

    private void Update()
    {
        int reward =
            Mathf.FloorToInt(
                (float)(GameManager.Instance.runEarnings / 1000000)
            );

        runEarningsText.text =
            "Run Earnings: " +
            GameManager.Instance.runEarnings.ToString("F0");

        prestigeRewardText.text =
            "Prestige Reward: " +
            reward +
            " PP";

        availablePPText.text =
            "Available PP: " +
            GameManager.Instance.prestigePoints;

        globalBonusText.text =
            "Global Bonus: +" +
            ((GameManager.Instance.globalProductionBonus - 1) * 100)
            .ToString("F0") +
            "%";
    }
    public void Prestige()
{
    int reward =
        Mathf.FloorToInt(
            (float)(GameManager.Instance.runEarnings / 1000000)
        );

    if (reward <= 0)
        return;

    GameManager.Instance.prestigePoints += reward;

    GameManager.Instance.totalPrestigePointsEarned += reward;

    GameManager.Instance.globalProductionBonus =
        1 + (GameManager.Instance.totalPrestigePointsEarned * 0.01);

    GameManager.Instance.money =
    GameManager.Instance.totalPrestigePointsEarned * 10000;
    GameManager.Instance.runEarnings = 0;

    foreach (MinerGenerator generator in GameManager.Instance.generators)
    {
        generator.owned = 0;

        generator.cost = generator.startingCost;

        generator.multiplier = 1;
        upgradeManager.ResetUpgrades();
    }
}
}