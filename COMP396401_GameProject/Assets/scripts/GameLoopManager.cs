using UnityEngine;
using System.Collections.Generic;
using Core.FSM;
using System.Linq;

public class GameLoopManager : MonoBehaviour
{
    public static readonly List<InvadingPawnStateMachine> CurrentEnemies = new List<InvadingPawnStateMachine>();
    public static readonly List<DefenseBehavoir> defensesInGame = new List<DefenseBehavoir>();
    public static Vector3[] NodePosition = new Vector3[1];
    public static float[] NodeDistances = new float[1];
    public static Queue<EnemyDamageData> damageData = new Queue<EnemyDamageData>();
    public static Queue<InvadingPawnStateMachine> EnemiesToRemove = new Queue<InvadingPawnStateMachine>();
    private DefenseBehavoir[] defenses;

    private void Start()
    {
        damageData = new Queue<EnemyDamageData>();
        EnemiesToRemove = new Queue<InvadingPawnStateMachine>();
        defenses = FindObjectsByType<DefenseBehavoir>(FindObjectsInactive.Exclude);
   }
    private void Update()
    {
        foreach (DefenseBehavoir defense in defensesInGame)
        {
            defense.target = DefenseTargeting.GetTarget(defense, DefenseTargeting.TargetType.Close);
            defense.Tick();
        }

        while (damageData.Count > 0)
        {
            EnemyDamageData CurrentDamageData = damageData.Dequeue();
            if (CurrentDamageData.TargetedEnemy == null) { continue; }

            Health health = CurrentDamageData.TargetedEnemy.GetComponentInChildren<Health>();
            if (health == null) { continue; }

            int safeResistance = Mathf.Max(1, CurrentDamageData.Resistance);
            int finalDamage = Mathf.Max(1, CurrentDamageData.TotalDamage / safeResistance);

            health.TakeDamage(finalDamage);
            if (health.health <= 0 && !EnemiesToRemove.Contains(CurrentDamageData.TargetedEnemy))
            {
                EnqueueEnemyToRemove(CurrentDamageData.TargetedEnemy);
            }
        }

        while (EnemiesToRemove.Count > 0)
        {
            InvadingPawnStateMachine enemyToRemove = EnemiesToRemove.Dequeue();
            if (enemyToRemove != null)
            {
                CurrentEnemies.Remove(enemyToRemove);
                Destroy(enemyToRemove.gameObject);
            }
        }
    }
    public static void EnqueueEnemyToRemove(InvadingPawnStateMachine enemy)
    {
        EnemiesToRemove.Enqueue(enemy);
    }
    public static void EnqueueDamageData(EnemyDamageData newdamageData)
    {
        damageData.Enqueue(newdamageData);
    }
}

public struct EnemyDamageData
{
    public EnemyDamageData(InvadingPawnStateMachine target, int damage, int resistance)
    {
        TargetedEnemy = target;
        TotalDamage = damage;
        Resistance = resistance;
    }
    public InvadingPawnStateMachine TargetedEnemy;
    public int TotalDamage;
    public int Resistance;
}