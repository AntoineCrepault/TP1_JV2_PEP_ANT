using System;
using UnityEngine;

public class PlayerHealthManager : Killable
{
    [SerializeField] private float InvulnerabilityTime;
    private float InvulnerabilityTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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
        Debug.Log(life);
    }
}
