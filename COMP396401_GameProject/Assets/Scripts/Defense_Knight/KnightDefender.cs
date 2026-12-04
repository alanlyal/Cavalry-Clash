using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class KnightDefender : MonoBehaviour
{
    [SerializeField] private Transform enemyBase;

    [SerializeField] private GameObject p1DespawnZone;


    private void Start()
    {

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        NavMeshAgent agent = GetComponent<NavMeshAgent>();


        enemyBase = GameObject.FindWithTag("EnemyBase").transform;

        ///==================================================================================


        Debug.Log("Enemy-Base Position:" + enemyBase.position);

        if (enemyBase == null || !agent.isOnNavMesh)
        {
            Debug.Log("Enemy-Base is missing or agent is not on nav mesh");
            return;
        }


        agent.SetDestination(enemyBase.position);

        Debug.Log("Agent Destination: " + agent.destination);

    }

    public void OnCollisionEnter(Collision p1DespawnZone)
    {
        if (p1DespawnZone.gameObject.CompareTag("P1DespawnZone"))
        {
            Debug.Log("P1 Knight Made it to Enemy Base");

            Destroy(gameObject);
        }

        

    }
}
