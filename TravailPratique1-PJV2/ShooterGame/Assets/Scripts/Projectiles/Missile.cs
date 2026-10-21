using UnityEngine;
using System.Collections;

public class Missile : Projectile
{
    Collider triger;
    [SerializeField] ParticleSystem ExplosionParticle;
    IEnumerator DeathEffect()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        triger.transform.localScale = Vector3.one * 10;

        ExplosionParticle.gameObject.SetActive(true);
        ExplosionParticle.Play();

        while (ExplosionParticle.IsAlive(true))
            yield return null;

        gameObject.SetActive(false);
    }
    void Awake()
    {
        triger = GetComponent<Collider>();
    }
    void Update()
    {
        
    }
}
