using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [SerializeField] private int BULLET_AMOUNT = 180;
    [SerializeField] private int MISSILES_AMOUNT = 30;

    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Missile missilePrefab;

    [SerializeField] private float fireRate = 5f;
    [SerializeField] private float missileFireRate = 1f;

    private InputAction attackAction;
    private InputAction missileAction;
    private float fireCounter = 0;
    private bool isShooting;
    private Bullet[] bullets;
    private Missile[] missiles;
    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        missileAction = InputSystem.actions.FindAction("Missile");

        bullets = new Bullet[BULLET_AMOUNT];

        for(int i = 0; i < BULLET_AMOUNT; i++)
        {
            bullets[i] = Instantiate(bulletPrefab);
            bullets[i].gameObject.SetActive(false);
        }

        missiles = new Missile[MISSILES_AMOUNT];

        for (int i = 0; i < MISSILES_AMOUNT; i++)
        {
            missiles[i] = Instantiate(missilePrefab);
            missiles[i].gameObject.SetActive(false);
        }

    }

    // Update is called once per frame
    void Update()
    {
        fireCounter -= Time.deltaTime;
        if( fireCounter < 0 ) fireCounter = 0;

        if (attackAction.IsPressed())
            isShooting = true;
        else if (missileAction.IsPressed())
            isShooting = false;


        if (isShooting &&  attackAction.IsPressed() && fireCounter <= 0)
        {
            foreach (Bullet bullet in bullets)
            {
                if (!bullet.isActiveAndEnabled)
                {
                    fireCounter = 1f/fireRate;
                    bullet.Shoot(gameObject.transform);
                    break;
                }
            }
        }
        if (!isShooting && missileAction.IsPressed() && fireCounter <= 0)
        {
            foreach (Missile missile in missiles)
            {
                if (!missile.isActiveAndEnabled)
                {
                    fireCounter = 1f / fireRate;
                    missile.Shoot(gameObject.transform);
                    break;
                }
            }
        }
    }
}
