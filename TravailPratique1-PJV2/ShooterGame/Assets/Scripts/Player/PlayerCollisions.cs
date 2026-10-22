using System;
using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private PlayerHealthManager healthManager;
    private Gun gun;
    [SerializeField] private int addedJumpsOnKill;

    void Start()
    {
        healthManager = GetComponent<PlayerHealthManager>();
        gun = gameObject.GetComponentInChildren<Gun>();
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

        if (collision.gameObject.CompareTag("PickupHealth"))
        {
        }

    }
}
