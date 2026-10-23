using System;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class PlayerHealthManager : Killable
{
    [SerializeField] private float InvulnerabilityTime;
    private float InvulnerabilityTimer;

    AudioSource playerHitSound;
    AudioSource playerDieSound;

    private IEnumerator DeathEffect()
    {
        playerDieSound.PlayOneShot(SoundManager.Instance.MarineDeathClip);

        while (playerDieSound.isPlaying)
            yield return null;

        base.OnDeath();
    }

    void Awake()
    {
        playerHitSound = GetComponent<AudioSource>();
        playerDieSound = GetComponent<AudioSource>();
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

    protected override void OnDeath()
    {
        StartCoroutine(DeathEffect());
    }

    public bool isInvulnerable()
    {
        return InvulnerabilityTimer > 0;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        InvulnerabilityTimer = InvulnerabilityTime;
        playerHitSound.PlayOneShot(SoundManager.Instance.MarineHurtClip);
    }

    public override void GainHealth(int health)
    {
        base.GainHealth(health);
    }
}
