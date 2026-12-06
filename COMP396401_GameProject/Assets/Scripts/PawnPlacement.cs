
using UnityEngine;


public class PawnPlacement : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private CoinSystem coinsSystem;
    [SerializeField] private Transform placementPlot;
 

    [Header("Pawn Prefabs")]
    //Pawn prefabs
    [SerializeField] private GameObject P2SoliderPrefab;
    [SerializeField] private GameObject P2HorseKnightPrefab;
    [SerializeField] private GameObject P2TankPrefab;

    [Header("Pawn Costs")]
    [SerializeField] private int P2SoliderCost = 3;
    [SerializeField] private int P2HorseKnightCost = 7; // you forgot to add Cost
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
    public void PlaceSoldierKnight()
    {
        PlacePawn(P2SoliderPrefab, placementPlot, P2SoliderCost);
    }

    public void PlaceHorseKnight()
    {
        PlacePawn(P2HorseKnightPrefab, placementPlot, P2HorseKnightCost);
    }

    public void PlaceTank()
    {
        PlacePawn(P2TankPrefab, placementPlot, P2TankCost);
    }

    



    public void PlacePawn(GameObject pawn, Transform placementPlot, int pawnCost)
    {
        //================================checks======================================================
        if (placementPlot == null) //plot = spawn point for pawn
        {
            return;
        }
        if (coinsSystem == null)
        {
            return;
        }
        if (pawn == null)
        {
            return;
        }

      

        //=========================checks funds=============================================
        if (coinsSystem.p2coinAmount < pawnCost)
        {
            Debug.Log("Not Enoughs Funds for Pawn");
            return;
        }

        //======================spends the amount of coins======================================
        coinsSystem.P2SpendCoins(pawnCost);

        //=============================Spawn Pawn=============================================

        Instantiate(pawn, placementPlot.position, Quaternion.identity);
        Debug.Log("Placed: " + pawn.name);  
    }
    // button short cut section using  up arrow and down arrow
    public void Update()
    {
        // UP ARROW TOP PLOT
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log($"Soldier:{SoldierKnightUI.activeSelf} Horse:{HorseKnightUI.activeSelf} Tank:{TankUI.activeSelf}");
            if (SoldierKnightUI.activeSelf)
            {
                PlacePawn(P2SoliderPrefab, topPlot.transform, P2SoliderCost);
                Debug.Log($"top plot placed {P2SoliderPrefab}");
            }
            else if (HorseKnightUI.activeSelf)
            {
                PlacePawn(P2HorseKnightPrefab, topPlot.transform, P2HorseKnightCost);
                Debug.Log($"top plot placed {P2HorseKnightPrefab}");
            }
            else if (TankUI.activeSelf)
            {
               PlacePawn(P2TankPrefab, topPlot.transform, P2TankCost);
               Debug.Log($"top plot placed {P2TankPrefab}");
         
            }
        }
        // DOWN ARROW BOTTOMPLOT
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
             if (SoldierKnightUI.activeSelf)
            {
                PlacePawn(P2SoliderPrefab, bottomPlot.transform, P2SoliderCost);
                Debug.Log($"bottom plot placed {P2SoliderPrefab}");
            }
            else if (HorseKnightUI.activeSelf)
            {
                PlacePawn(P2HorseKnightPrefab, bottomPlot.transform, P2HorseKnightCost);
                Debug.Log($"Bottom plot placed {P2HorseKnightPrefab}");
            }
            else if (TankUI.activeSelf)
            {
               PlacePawn(P2TankPrefab, bottomPlot.transform, P2TankCost);
              Debug.Log($"bottom plot placed {P2TankPrefab}");
                
            }
        }
    }
}
