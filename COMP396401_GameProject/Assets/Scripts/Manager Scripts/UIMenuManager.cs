
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMenuManager : MonoBehaviour
{
    // changes this to reflect on multiple Levels, etc
    [SerializeField] private GameObject LvSelectorPanel;
    [SerializeField] private GameObject ControlsPanel;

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
        LvSelectorPanel.SetActive(true);
    }

    public void CloseLvSelect()
    {
        LvSelectorPanel.SetActive(false);
    }

    public void OpenControls()
    {
        ControlsPanel.SetActive(true);
    }

    public void CloseControls()
    {
        ControlsPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
