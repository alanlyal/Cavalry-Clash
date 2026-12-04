using UnityEngine;

public class PawnPlacement1 : MonoBehaviour
{
    [Header("UI Panels")]

    [SerializeField] private GameObject SoldierKnightUI;
    [SerializeField] private GameObject HorseKnightUI;
    [SerializeField] private GameObject TankUI;


    public void OpenSoldierKnightUI()
    {
        SoldierKnightUI.SetActive(true);
        HorseKnightUI.SetActive(false);
        TankUI.SetActive(false);
    }

    public void CloseOpenSoldierKnightUI()
    {
        SoldierKnightUI.SetActive(false);
    }

    public void OpenHorseKnightUI()
    {
        HorseKnightUI.SetActive(true);
        SoldierKnightUI.SetActive(false);
        TankUI.SetActive(false);
    }

    public void CloseHorseKnightUI()
    {
        HorseKnightUI.SetActive(false);
    }

    public void OpenTankUI()
    {
        TankUI.SetActive(true);
        SoldierKnightUI.SetActive(false);
        HorseKnightUI.SetActive(false);
    }

    public void CloseTankUI()
    {
        TankUI.SetActive(false);

    }

    public void CloseAllBuyUI()
    {
        SoldierKnightUI.SetActive(false);
        HorseKnightUI.SetActive(false);
        TankUI.SetActive(false);
    }



}//end
