using System;
using TMPro;
using UnityEngine;

public class PlayerHealthManager : Killable
{
    private string SPRITE_REFERENCE = "<sprite=0>";
    [SerializeField] private float InvulnerabilityTime;
    private float InvulnerabilityTimer;
    [SerializeField] private TextMeshProUGUI healthIndicator;

    void Start()
    {
        updateHealthIndicator();
    }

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
        updateHealthIndicator();
    }

    private void updateHealthIndicator()
    {
        healthIndicator.text = life.ToString() + SPRITE_REFERENCE;
    }

    public override void GainHealth(int health)
    {
        base.GainHealth(health);
        updateHealthIndicator();
    }
}
