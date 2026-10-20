using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [SerializeField] private int BULLET_AMOUNT = 180;
    [SerializeField] private Bullet bulletPrefab;

    [SerializeField] private float fireRate = 0.1f;
    private InputAction attackAction;
    private float fireCounter = 0;
    private Bullet[] bullets;
    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");

        bullets = new Bullet[BULLET_AMOUNT];

        for(int i = 0; i < BULLET_AMOUNT; i++)
        {
            bullets[i] = Instantiate(bulletPrefab);
            bullets[i].gameObject.SetActive(false);
        }

    }

    // Update is called once per frame
    void Update()
    {
        fireCounter -= Time.deltaTime;
        if( fireCounter < 0 ) fireCounter = 0;

        if (attackAction.IsPressed() && fireCounter <= 0)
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
    }
}
