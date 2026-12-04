using UnityEngine;

public class KnightPlacement : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private CoinSystem coinsSystem;
    [SerializeField] private Transform[] placementPlots; //ADJUST PLACEMENT PLOTS

    [Header("Knight")]
    //knight placement
    [SerializeField] private GameObject KnightGuardPrefab;
    [SerializeField] private int KnightCost = 3;

  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coinsSystem = FindAnyObjectByType<CoinSystem>();
    }

    //======= knight button ===========
    public void PlaceKnight()
    {
        foreach(Transform plot in placementPlots)
        {
            PlacePawn(KnightGuardPrefab, plot); //ADJUST PLACEMENT PLOTS SO ITS NOT BOTH PLACED

            Debug.Log("Placed Knight");
        }
    }

    public void PlacePawn(GameObject pawn, Transform placementPlot)
    {
        //================================checks======================================================
        if (placementPlot == null) //plot = spawn point for pawn
        {
            Debug.Log("No plot for knight selected");
            return;
        }
        if (coinsSystem == null)
        {

            Debug.Log("No coin system for knight selected");
            return;
        }
        if (pawn == null)
        {
            Debug.Log("No pawn for knight selected");

            return;
        }


        //======= knight cost =====================

        if (coinsSystem.p1coinAmount < KnightCost)
        {
            Debug.Log("Not Enoughs Funds for Knight");
            return;
        }

        coinsSystem.P1SpendCoins(KnightCost);


        //===== spawn knight  ==============

        Instantiate(pawn, placementPlot.position, Quaternion.identity);
        Debug.Log("Placed Knight");
    }


   


}//script end
