using UnityEngine;

public class Killable : MonoBehaviour
{
    [SerializeField] int startingLife = 1;
    [SerializeField] private int life;

    void OnEnable()
    {
        life = startingLife;
    }

    public void Update()
    {
        CheckDeath();
    }

    public void TakeDamage(int damage)
    {
        if (life <= 0 || damage <= 0) return;

        life -= damage;
    }

    public void Die()
    {
        gameObject.SetActive(false);
    }

    public void CheckDeath()
    {
        if (life <= 0)
            Die();
    }
}