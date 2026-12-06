
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMenuManager : MonoBehaviour
{
    // changes this to reflect on multiple Levels, etc
    [SerializeField] private GameObject MainMenuPanel;
    [SerializeField] private GameObject LvSelectorPanel;
    public void SelectLvEasy()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameLvl1");
        Debug.Log("Entered GameLvl1");
    }
    public void SelectLvMedium()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameLvl2");
        Debug.Log("Entered GameLvl2");
    }
    public void SelectLvHard()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameLvl3");
        Debug.Log("Entered GameLvl2");
    }
    public void OpenLvSelect()
    {
        MainMenuPanel.SetActive(false);
        LvSelectorPanel.SetActive(true);
    }
}
