using System;
using UnityEngine;

public class TripleShot : Collectible
{
    [SerializeField] float effectDuration;
    [SerializeField] float fireRate;
    [SerializeField] bool overrideColors;
    [SerializeField] Color color;
    [SerializeField] Color emissionColor;
    [SerializeField] float spread;
    [SerializeField] int boltAmount;
    protected override void ApplyEffects(GameObject player)
    {
        base.ApplyEffects(player);
        Gun gun = player.GetComponentInChildren<Gun>();
        gun.AddMultiShotTime(effectDuration);
        gun.SetMultishotSpread(spread);
        gun.SetMultishotAmount(boltAmount);

        if(fireRate > 0)
        {
            gun.SetFirerate(fireRate);
        }
        if (overrideColors) { 
            gun.SetBoltColor(color);
            gun.SetBoltEmissionColor(emissionColor);
        }
    }
}
