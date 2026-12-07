using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    public GameObject minePanel;
    public GameObject upgradePanel;
    public GameObject prestigePanel;

    public CanvasGroup generatorScroll;

    public Button mineButton;
    public Button upgradeButton;
    public Button prestigeButton;
    public Button worldsButton;

    private Color selectedColor =
        new Color32(70, 70, 90, 255);

    private Color normalColor =
        new Color32(120, 120, 140, 255);

    public void ShowMine()
{
    Debug.Log("SHOW MINE");

    generatorScroll.alpha = 1f;
    generatorScroll.interactable = true;
    generatorScroll.blocksRaycasts = true;

    minePanel.SetActive(true);
    upgradePanel.SetActive(false);
    prestigePanel.SetActive(false);

    UpdateTabVisuals(mineButton);
}

    public void ShowUpgrades()
    {
        generatorScroll.alpha = 0f;
        generatorScroll.interactable = false;
        generatorScroll.blocksRaycasts = false;

        minePanel.SetActive(false);
        upgradePanel.SetActive(true);
        prestigePanel.SetActive(false);

        UpdateTabVisuals(upgradeButton);
    }

    public void ShowPrestige()
    {
        generatorScroll.alpha = 0f;
        generatorScroll.interactable = false;
        generatorScroll.blocksRaycasts = false;

        minePanel.SetActive(false);
        upgradePanel.SetActive(false);
        prestigePanel.SetActive(true);

        UpdateTabVisuals(prestigeButton);
    }

    private void UpdateTabVisuals(Button selectedButton)
    {
        ResetButton(mineButton);
        ResetButton(upgradeButton);
        ResetButton(prestigeButton);

        selectedButton.transform.localScale =
            new Vector3(0.9f, 0.9f, 1f);

        selectedButton.image.color =
            selectedColor;
    }

    private void ResetButton(Button button)
    {
        if (button == null) return;

        button.transform.localScale = Vector3.one;
        button.image.color = normalColor;
    }
}