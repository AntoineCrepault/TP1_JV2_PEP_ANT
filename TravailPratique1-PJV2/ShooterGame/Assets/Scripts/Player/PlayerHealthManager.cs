using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class PlayerHealthManager : Killable
{
    [SerializeField] private UnityEvent<Transform> playerDied;
    [SerializeField] private float InvulnerabilityTime;
    private float InvulnerabilityTimer;

    AudioSource playerSound;

    private IEnumerator DeathEffect()
    {
        playerSound.PlayOneShot(SoundManager.Instance.MarineDeathClip);

        while (playerSound.isPlaying)
            yield return null;

        base.OnDeath();
    }

    void Awake()
    {
        playerSound = GetComponent<AudioSource>();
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
        playerDied.Invoke(transform);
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
        playerSound.PlayOneShot(SoundManager.Instance.MarineHurtClip);
    }

    public override void GainHealth(int health)
    {
        base.GainHealth(health);
    }
}
