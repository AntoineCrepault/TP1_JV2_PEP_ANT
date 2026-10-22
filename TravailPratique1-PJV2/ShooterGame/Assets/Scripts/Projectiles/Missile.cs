using UnityEngine;
using System.Collections;

public class Missile : Projectile
{
    Collider collider;
    [SerializeField] GameObject body;
    [SerializeField] ParticleSystem ExplosionParticle;
    [SerializeField] ParticleSystem smoke;

    IEnumerator DeathEffect()
    {
        smoke.Stop();
        body.SetActive(false);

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

        transform.localScale = originalScale;

        smoke.gameObject.SetActive(true);
        smoke.Play();

        ExplosionParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ExplosionParticle.gameObject.SetActive(false);
    }
    public override void OnHitEffect()
    {
        ChangeToTriger();
        collider.enabled = false;
        StopPhysics();
        StartCoroutine(DeathEffect());
    }
    void ChangeToTriger()
    {
        collider.isTrigger = true;
        collider.transform.localScale = Vector3.one * 12f;

    }
}
