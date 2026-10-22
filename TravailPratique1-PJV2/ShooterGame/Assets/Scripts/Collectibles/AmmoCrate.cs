using System;
using UnityEngine;

public class AmmoCrate : Collectible
{
    [SerializeField] int ammoCount;
    protected override void applyEffects(GameObject player)
    {
        Gun gun = player.GetComponentInChildren<Gun>();
        gun.AddMissileAmmo(ammoCount);
    }
}
