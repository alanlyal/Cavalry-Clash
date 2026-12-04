using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    [SerializeField] private int P2HorseKnight = 7;
    [SerializeField] private int P2TankCost = 15;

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
        PlacePawn(P2HorseKnightPrefab, placementPlot, P2HorseKnight);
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
}
