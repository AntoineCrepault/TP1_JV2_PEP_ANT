using UnityEngine;

public class Killable : MonoBehaviour
{
    [SerializeField] protected int startingLife = 1;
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

    public void GainHealth(int health)
    {
        if (isDying || health <= 0) return;

        life += health;
    }
}