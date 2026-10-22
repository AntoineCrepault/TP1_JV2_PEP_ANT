using System;
using TMPro;
using UnityEngine;

public class PlayerHealthManager : Killable
{
    [SerializeField] private float InvulnerabilityTime;
    private float InvulnerabilityTimer;

     public override void Update()
    {
        if(InvulnerabilityTimer > 0)
        {
            InvulnerabilityTimer -= Time.deltaTime;
            if(InvulnerabilityTimer < 0)
            {
                InvulnerabilityTimer = 0;
            }
        }

        base.Update();

        
        //TODO : Death effect
    }

    public bool isInvulnerable()
    {
        return InvulnerabilityTimer > 0;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        InvulnerabilityTimer = InvulnerabilityTime;
    }

    public override void GainHealth(int health)
    {
        base.GainHealth(health);
    }
}
