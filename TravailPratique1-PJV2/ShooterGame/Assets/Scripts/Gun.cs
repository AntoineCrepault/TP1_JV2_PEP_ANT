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
    private bool isFireMissile;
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
        fireCounter = Mathf.Max(0f, fireCounter - Time.deltaTime);

        if (!attackAction.IsPressed())
            isShooting = false;

        if (!missileAction.IsPressed())
            isFireMissile = false;

        if (!isFireMissile && attackAction.IsPressed())
            isShooting = true;

        if (!isShooting && missileAction.IsPressed())
            isFireMissile = true;

        if (fireCounter > 0f) return;

        if (isShooting)
        {
            foreach (Bullet bullet in bullets)
            {
                if (!bullet.isActiveAndEnabled)
                {
                    fireCounter = 1f / fireRate;
                    bullet.Shoot(transform);
                    break;
                }
            }
        }
        else if (isFireMissile)
        {
            foreach (Missile missile in missiles)
            {
                if (!missile.isActiveAndEnabled)
                {
                    fireCounter = 1f / missileFireRate;
                    missile.Shoot(transform);
                    break;
                }
            }
        }
    }
}
