using System.Threading;
using UnityEngine;

public class PawnDamage : MonoBehaviour
{

    [Header("Pawn Damage")]
    [SerializeField] private int damage = 10;

    [Header("Damage Cooldown")]
    [SerializeField] private float damageCooldown = 3f;
    private float timeToDamage = 0f;

    private LevelManager levelManager;

    public void Start()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
    }


    //DAMAGE ================================================================

    //Damage that pawn does =====================================
    public int GetDamage()
    {
        return damage;
    }



    //Pawn takes damage while in collision ================================
    private void OnTriggerStay(Collider other)
    {
        //check timer
        if (Time.time < timeToDamage) // checks if current time is lower then the "TimetoDamage" it means that the pawn doesnt damage
        {
            return;
        }

        //only attack enemies if they dont have the player 2 tag - otherwise cancel attack/return
        if (other.CompareTag("Enemy"))
        {
            return;
        }


        Health targetPawn = other.GetComponent<Health>();

       if(targetPawn != null){

            targetPawn.TakeDamage(damage);
            Debug.Log("Damage Taken:" + damage);

            timeToDamage = Time.time + damageCooldown; //timetoDamage = time until pawn can next attack
            //^^^ time to damage = current time + cool down

            return;
       }
       

        //Check if hitting castle
        if (levelManager != null && levelManager.IsCastle(other))
        {
            levelManager.DamageCastle(damage);
            Debug.Log ("Castle Damage Taken: " + damage);
            Destroy(gameObject);
        }
    }

}
