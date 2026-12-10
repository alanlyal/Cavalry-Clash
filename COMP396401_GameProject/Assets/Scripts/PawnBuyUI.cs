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

    //added for keyboard player 2 support
    //note I dont have numpad, Alpha# is the number row above keyboard
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Keypad1) || Input.GetKeyDown(KeyCode.Alpha1)) // numpad 1 for knights or 1
        {
            Debug.Log("numpad 1/ 1 was clicked opening Soldier UI");
            OpenSoldierKnightUI();
        }
        if (Input.GetKeyDown(KeyCode.Keypad2) || Input.GetKeyDown(KeyCode.Alpha2)) // numpad 2 for HorseKnights or 2
        {
            Debug.Log("numpad 2 /2  was clicked opening HonseKnight UI");
            OpenHorseKnightUI();
        }
        if (Input.GetKeyDown(KeyCode.Keypad3) || Input.GetKeyDown(KeyCode.Alpha3)) // numpad 3 for Tank or 3
        {
            Debug.Log("numpad 3 / 3 was clicked opening tank UI");
            OpenTankUI();
        }
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.B)) // escape to close all menu
        {
            Debug.Log("all buy menus closed");
            CloseAllBuyUI();
        }
    }

}//end
