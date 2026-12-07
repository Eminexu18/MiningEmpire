using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;

    public GameObject generatorScroll;
    public GameObject minePanel;
    public GameObject upgradePanel;
    public GameObject prestigePanel;

    public GameObject navigationBar;

    private void Start()
    {
        mainMenuPanel.SetActive(true);

        generatorScroll.SetActive(false);
        minePanel.SetActive(false);
        upgradePanel.SetActive(false);
        prestigePanel.SetActive(false);

        navigationBar.SetActive(false);
    }

    public void PlayGame()
    {
        mainMenuPanel.SetActive(false);

        generatorScroll.SetActive(true);
        minePanel.SetActive(true);

        upgradePanel.SetActive(false);
        prestigePanel.SetActive(false);

        navigationBar.SetActive(true);

        FindFirstObjectByType<TabManager>().ShowMine();
    }
}