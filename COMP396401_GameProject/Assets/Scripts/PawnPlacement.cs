using UnityEngine;
using UnityEngine.AI;


public class PawnPlacement : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private CoinSystem coinsSystem;
    [SerializeField] private Transform[] placementPlots;
 

    [Header("Pawn Prefabs")]
    //Pawn prefabs
    [SerializeField] private GameObject P2SoliderPrefab;
    [SerializeField] private GameObject P2HorseKnightPrefab;
    [SerializeField] private GameObject P2TankPrefab;

    [Header("Pawn Costs")]
    [SerializeField] private int P2SoliderCost = 3;
    [SerializeField] private int P2HorseKnightCost = 7;
    [SerializeField] private int P2TankCost = 15;

    [Header("PawnPlacement Panels")] // added this so for the keyboard short cut it uses if the respective panel is open then place what is bought
    [SerializeField] private GameObject SoldierKnightUI;
    [SerializeField] private GameObject HorseKnightUI;
    [SerializeField] private GameObject TankUI;
    [SerializeField] private GameObject topPlot;
    [SerializeField] private GameObject bottomPlot;

    public void Start()
    {
        coinsSystem = FindAnyObjectByType<CoinSystem>();
    }


    //============================button methods =================================
    public void PlaceSoldierKnight(int plotIndex)
    {
        if (IsValidPlotIndex(plotIndex))
        {
            PlacePawn(P2SoliderPrefab, placementPlots[plotIndex], P2SoliderCost);
        }
    }

    public void PlaceHorseKnight(int plotIndex)
    {
        if (IsValidPlotIndex(plotIndex))
        {
            PlacePawn(P2HorseKnightPrefab, placementPlots[plotIndex], P2HorseKnightCost);
        }
    }

    public void PlaceTank(int plotIndex)
    {
        if (IsValidPlotIndex(plotIndex))
        {
            PlacePawn(P2TankPrefab, placementPlots[plotIndex], P2TankCost);
        }
    }

    private bool IsValidPlotIndex(int plotIndex)
    {
        if (placementPlots == null || plotIndex < 0 || plotIndex >= placementPlots.Length) { return false; }
        return true;
    }

    public void PlacePawn(GameObject pawn, Transform targetPlot, int pawnCost)
    {
        //================================checks======================================================
        if (targetPlot == null) //plot = spawn point for pawn
        {
            return;
        }
        if (coinsSystem.p2coinAmount < pawnCost)
        {
            return;
        }

        if (NavMesh.SamplePosition(targetPlot.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            coinsSystem.P2SpendCoins(pawnCost);

            Instantiate(pawn, hit.position, Quaternion.identity);
        }
    }

    // button short cut section using  up arrow and down arrow
    public void Update()
    {
      
        //1, 2, 3 keys to switch active UI Panel / Unit Selection
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            SelectUnitPanel(SoldierKnightUI);
        }

        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            SelectUnitPanel(HorseKnightUI);
        }

        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            SelectUnitPanel(TankUI);
        }

        //UP ARROW TOP PLOT
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            SelectedLane(0);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            SelectedLane(1);
        }
    }

    private void SelectUnitPanel(GameObject activePanel)
    {
        if (SoldierKnightUI != null) SoldierKnightUI.SetActive(activePanel == SoldierKnightUI);
        if (HorseKnightUI != null) HorseKnightUI.SetActive(activePanel == HorseKnightUI);
        if (TankUI != null) TankUI.SetActive(activePanel == TankUI);
    }

    private void SelectedLane(int plotIndex)
    {
        if (!IsValidPlotIndex(plotIndex)) return;

        if (SoldierKnightUI != null && SoldierKnightUI.activeSelf)
        {
            PlaceSoldierKnight(plotIndex);
        }

        if (HorseKnightUI != null && HorseKnightUI.activeSelf)
        {
            PlaceHorseKnight(plotIndex);
        }

        if (TankUI != null && TankUI.activeSelf)
        {
            PlaceTank(plotIndex);
        }
    }
}
