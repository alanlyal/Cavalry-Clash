using Core.FSM;
using UnityEngine;
public interface IDamageMethod
{
    public void DamageTick(InvadingPawnStateMachine Target);
    public void Init(int Damage, int RPM); //Init mean initialize 
}

public class DefenseDamage : MonoBehaviour, IDamageMethod
{
    private int Damage;
    private int RPM;
    private float delay;

    public void Init(int Damage, int RPM)
    {
        this.Damage = Damage;
        this.RPM = Mathf.Max(1, RPM);
        delay = 60f / this.RPM;
    }

    public void DamageTick(InvadingPawnStateMachine Target)
    {
        if (Target != null)
        {
            if (delay > 0f)
            {
                delay -= Time.deltaTime;
                return;
            }

            GameLoopManager.EnqueueDamageData(new EnemyDamageData(Target, Damage, Target.DamageResit));
            delay = 60f / RPM;
        }
    }
  
}
