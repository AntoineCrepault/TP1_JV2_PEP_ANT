using UnityEngine;

public class Killable : MonoBehaviour
{
    [SerializeField] int startingLife = 1;
    [SerializeField] private int life;

    protected bool isDying;

    protected virtual void OnEnable()
    {
        life = startingLife;
        isDying = false;
    }

    public void TakeDamage(int damage)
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

    public void kill()
    {
        life = 0;
    }

    protected virtual void OnDeath()
    {
        gameObject.SetActive(false);
    }
}