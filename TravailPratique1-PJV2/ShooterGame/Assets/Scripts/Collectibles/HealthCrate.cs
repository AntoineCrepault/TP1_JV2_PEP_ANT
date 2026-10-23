using System;
using UnityEngine;

public class HealthCrate : Collectible
{
    [SerializeField] int healAmount;
    protected override void ApplyEffects(GameObject player)
    {
        base.ApplyEffects(player);
        PlayerHealthManager healthManager = player.GetComponent<PlayerHealthManager>();
        healthManager.GainHealth(healAmount);
    }
}
