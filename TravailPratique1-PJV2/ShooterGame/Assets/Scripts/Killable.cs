using UnityEngine;

public abstract class Killable : MonoBehaviour
{
    [SerializeField] protected int startingLife = 1;

    [SerializeField] HealthBar healthBar;

    protected AudioSource deathSound;
    protected int life;
    public int contactDamage;

    protected bool isDying;

    protected virtual void OnEnable()
    {
        life = startingLife;
        isDying = false;
    }

    public virtual void Update()
    {
        CheckDeath();
        if(healthBar != null)
        {
            healthBar.UpdateHeathBar(life, startingLife);
        }
    }

    public virtual void TakeDamage(int damage)
    {
        if (isDying || damage <= 0) return;

        life -= damage;
    }

    public void CheckDeath()
    {
        if (life <= 0)
            Die();
    }

    public void Die()
    {
        if (isDying) return;

        isDying = true;
        OnDeath();
    }

    public void Kill()
    {
        life = 0;
    }

    protected virtual void OnDeath()
    {
        gameObject.SetActive(false);
    }

    public virtual void GainHealth(int health)
    {
        if (isDying || health <= 0) return;

        if (life + health >= startingLife)
        {
            life = startingLife;
            return;
        }

        life += health;
    }
}