using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [SerializeField] private int BULLET_AMOUNT = 180;
    [SerializeField] private Bullet bulletPrefab;
    private InputAction attackAction;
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
        if (attackAction.IsPressed())
        {
            foreach (Bullet bullet in bullets)
            {
                if (!bullet.isActiveAndEnabled)
                {
                    bullet.Shoot(gameObject.transform);
                }
            }
        }
    }
}
