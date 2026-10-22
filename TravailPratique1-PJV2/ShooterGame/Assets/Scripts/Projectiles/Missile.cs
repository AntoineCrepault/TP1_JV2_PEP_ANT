using UnityEngine;
using System.Collections;

public class Missile : Projectile
{
    Collider collider;
    [SerializeField] GameObject body;
    [SerializeField] ParticleSystem ExplosionParticle;

    IEnumerator DeathEffect()
    {
        body.SetActive(false);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        collider.isTrigger = true;

        collider.transform.localScale = Vector3.one * 3f;

        ExplosionParticle.gameObject.SetActive(true);
        ExplosionParticle.Play();

        while (ExplosionParticle.IsAlive(true))
            yield return null;

        gameObject.SetActive(false);
    }
    protected override void Awake()
    {
        base.Awake();
        collider = GetComponent<Collider>();
    }
    void OnEnable()
    {
        body.SetActive(true);
        collider.isTrigger = false;
        hit = false;
        transform.localScale = originalScale;

        ExplosionParticle.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
        ExplosionParticle.gameObject.SetActive(false);
    }
    public override void OnHitEffect()
    {
        hit = true;
        StartCoroutine(DeathEffect());
    }
}
