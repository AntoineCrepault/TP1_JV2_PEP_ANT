using System.Collections;
using UnityEngine;

public class Portal : Killable
{
    [SerializeField] ParticleSystem deathParticle;
    IEnumerator DeathEffect()
    {
        deathParticle.gameObject.SetActive(true);
        deathParticle.Play();
        GetComponent<MeshRenderer>().enabled = false;

        while (deathParticle.IsAlive(true))
            yield return null;

        gameObject.SetActive(false);
    }

    public override void Update()
    {
        base.Update();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Projectile"))
        {
            hit(other.gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            hit(collision.gameObject);
        }
    }

    void hit(GameObject gameObject)
    {
        Projectile projectile = gameObject.GetComponent<Projectile>();
        TakeDamage(projectile.getDamage());
    }

    protected override void OnDeath()
    {
        StartCoroutine(DeathEffect());
    }
}
