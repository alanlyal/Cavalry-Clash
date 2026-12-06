using UnityEngine;
public class DefenseUI : MonoBehaviour


{
    [Header("UI Panels")]

    [SerializeField] private GameObject CrossBowUI;
    [SerializeField] private GameObject CannonUI;
    [SerializeField] private GameObject KnightUI;

    
    public void OpenCrossBowUI()
    {
        CrossBowUI.SetActive(true);
        CannonUI.SetActive(false);
        KnightUI.SetActive(false);
    }
    public void CloseCrossBowUI() 
    {
        CrossBowUI.SetActive(false);
    }
    public void OpenCanonUI()
    {
        CannonUI.SetActive(true);
        CrossBowUI.SetActive(false);
        KnightUI.SetActive(false);
    }
    public void CloseCanonUI()
    {
        CannonUI.SetActive(false);
    }
    public void CloseAllBuyUI()
    {
        CannonUI.SetActive(false);
        CrossBowUI.SetActive(false);
        KnightUI.SetActive(false);
    }

    public void OpenKnightPlacement()
    {
        KnightUI.SetActive(true);
        CannonUI.SetActive(false);
        CrossBowUI.SetActive(false);
    }
    public void CloseKnightPlacement()
    {
        KnightUI.SetActive(false);
    }
}
