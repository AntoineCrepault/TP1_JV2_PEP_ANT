using System;
using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private PlayerHealthManager healthManager;
    private PlayerMovement movementManager;
    [SerializeField] private int addedJumpsOnKill;

    void Start()
    {
        healthManager = GetComponent<PlayerHealthManager>();
        movementManager = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !healthManager.isInvulnerable())
        {
            Killable enemy = collision.gameObject.GetComponent<Killable>();

            healthManager.TakeDamage(enemy.contactDamage);
        }
    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.CompareTag("Enemy")) // Le trigger d'un ennemi sert de zone où le joueur peut faire des dégâts sans prendre de dommages. 
        {
            movementManager.addJumps(addedJumpsOnKill);
        }
    }
}
