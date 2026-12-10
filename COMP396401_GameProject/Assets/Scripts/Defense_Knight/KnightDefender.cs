using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(NavMeshAgent))]
public class KnightDefender : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Transform enemyBase;
    [SerializeField] private GameObject p1DespawnZone;

    [Header("Combat")]
    [SerializeField] private string enemyTag = "Enemy";
    [SerializeField] private float attackRange = 5.0f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private int damage = 5;

    private NavMeshAgent agent;
    private Transform currentTarget;
    private float attackTimer;


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject destination = GameObject.FindWithTag("EnemyBase");
        if (destination != null)
        {
            enemyBase = destination.transform;
        }

        if (enemyBase == null || !agent.isOnNavMesh) { return; }

        agent.SetDestination(enemyBase.position);
        Debug.Log("Agent Destination: " + agent.destination);
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;
        FindClosestEnemyInRange();

        if (currentTarget != null)
        {
            agent.isStopped = true;
            FaceTarget(currentTarget);

            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                AttackEnemy(currentTarget);
                attackTimer = attackCooldown;
            }
        }

        else
        {
            if (agent.isStopped)
            {
                agent.isStopped = false;
                if (enemyBase != null)
                {
                    agent.SetDestination(enemyBase.position);
                }
            }
        }
    }

    private void FindClosestEnemyInRange()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        float closestDistance = attackRange;
        Transform nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance <= closestDistance)
            {
                closestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }

        currentTarget = nearestEnemy;
    }

    private void FaceTarget(Transform target)
    {
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void AttackEnemy(Transform target)
    {
        Health enemyHealth = target.GetComponentInChildren<Health>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }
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
