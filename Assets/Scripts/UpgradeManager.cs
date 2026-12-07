using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    public MinerGenerator miner;
    public MinerGenerator excavator;
    public Button minerUpgradeButton;
    public Button excavatorUpgradeButton;

    public TextMeshProUGUI minerUpgradeText;
    public TextMeshProUGUI excavatorUpgradeText;

    public bool minerUpgradeBought = false;
    public bool excavatorUpgradeBought = false;

    public void BuyMinerUpgrade()
{
    if (minerUpgradeBought)
        return;

    if (GameManager.Instance.money >= 1000)
    {
        GameManager.Instance.money -= 1000;

        miner.productionPerCycle *= 1.25;

        minerUpgradeBought = true;

        minerUpgradeButton.interactable = false;
        minerUpgradeText.text = "PURCHASED";
    }
}

    public void BuyExcavatorUpgrade()
{
    if (excavatorUpgradeBought)
        return;

    if (GameManager.Instance.money >= 5000)
    {
        GameManager.Instance.money -= 5000;

        excavator.productionPerCycle *= 1.25;

        excavatorUpgradeBought = true;

        excavatorUpgradeButton.interactable = false;
        excavatorUpgradeText.text = "PURCHASED";
    }
}
public void ResetUpgrades()
{
    minerUpgradeBought = false;
    excavatorUpgradeBought = false;

    miner.productionPerCycle = 1;
    excavator.productionPerCycle = 25;

    minerUpgradeButton.interactable = true;
    excavatorUpgradeButton.interactable = true;

    minerUpgradeText.text = "Buy Upgrade ($1000)";
    excavatorUpgradeText.text = "Buy Upgrade ($5000)";
}
}