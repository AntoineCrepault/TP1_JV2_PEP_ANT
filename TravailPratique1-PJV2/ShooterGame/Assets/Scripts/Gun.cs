using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Gun : MonoBehaviour
{
    private string SPRITE_REFERENCE = "<sprite=0>";
    [SerializeField] private int BULLET_AMOUNT = 180;
    [SerializeField] private int MISSILES_AMOUNT = 30;
    [SerializeField] private int INITIAL_MISSILES = 5;
    [SerializeField] private TextMeshProUGUI missileField;
    [SerializeField] private TextMeshProUGUI tripleShotField;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Missile missilePrefab;
    [SerializeField] private float baseBoltFirerate = 5f;
    [SerializeField] private float missileFireRate = 1f;
    [SerializeField] private int missileAmmo;
    [SerializeField] private float multiShotSpread = 20f; //Pourrait y avoir une méthode pour la changer, mais il y a vraiment juste triple shot en ce moment
    [SerializeField] private int multiShotAmount = 3; //Pourrait y avoir une méthode pour la changer, mais il y a vraiment juste triple shot en ce moment
    private float multiShotTimer;

    private InputAction attackAction;
    private InputAction missileAction;
    private float currentBoltFirerate;
    private float fireCounter = 0;
    private bool isShooting;
    private bool isFireMissile;
    private Bullet[] bullets;
    private Missile[] missiles;
    private List<Bullet> multishotBullets = new List<Bullet>();
    protected AudioSource fireSound;
    void Start()
    {
        fireSound = GetComponent<AudioSource>();
        attackAction = InputSystem.actions.FindAction("Attack");
        missileAction = InputSystem.actions.FindAction("Missile");

        bullets = new Bullet[BULLET_AMOUNT];
        missileAmmo = INITIAL_MISSILES;

        currentBoltFirerate = baseBoltFirerate;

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

        UpdateMissileField();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMultiShotField();

        multiShotTimer = Mathf.Max(0f, multiShotTimer - Time.deltaTime);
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
            if(multiShotTimer > 0f)
            {
                MultiShot();
            }
            else
            {
                SetFirerate(baseBoltFirerate);
                ResetBoltColors();
                ShootBolt();
            }
        }
        else if (isFireMissile)
        {
            ShootMissile();
            UpdateMissileField();
        }
    }

    private void ShootMissile()
    {
        Missile missile = GetFreeMissile();
        if (missile == null) return;

        fireCounter = 1f / missileFireRate;

        fireSound.PlayOneShot(SoundManager.Instance.MissileClip);

        missile.Shoot(transform.position,transform.rotation);
        missileAmmo--;
    }

    private void ShootBolt()
    {
        Bullet bullet = GetFreeBullet();
        if (bullet == null) return;

        fireSound.PlayOneShot(SoundManager.Instance.ShootClip);

        fireCounter = 1f / currentBoltFirerate;
        bullet.Shoot(transform.position, transform.rotation);
    }

    private void MultiShot()
    {
        if(multiShotAmount < 2)
        {
            Debug.LogError("Stop messing around. A multishot has to use more than a single bullet. It's MULTI shot.");
            return;
        }

        //Préparer les balles
        for (int i = 0; i < multiShotAmount; i++)
        {
            Bullet bullet = GetFreeBullet();
            multishotBullets.Add(bullet);

            if (bullet == null) {
                ClearMultishotBullets(); //Annulation complète si on a pas assez de balles
                return;
            }
            bullet.gameObject.SetActive(true);
        }
        //////

        //I can feel my brain getting bigger as I'm writing this ngl
        float trueSpread = 2 * multiShotSpread;
        Quaternion startAngle = transform.rotation * Quaternion.Euler(0, -multiShotSpread, 0); 
        int trueSpreadDivider = multiShotAmount - 1;

        fireSound.PlayOneShot(SoundManager.Instance.PowerShotClip);

        for (int i = 0; i < multiShotAmount; i++) { 
            Quaternion newAngle = startAngle * Quaternion.Euler(0, (i* trueSpread/trueSpreadDivider), 0);
            multishotBullets[i].Shoot(transform.position, newAngle);
        }

        fireCounter = 1f / currentBoltFirerate;
        FreeMultishotBullets();
    }

    private void UpdateMissileField()
    {
        missileField.text = missileAmmo.ToString() + SPRITE_REFERENCE;
    }

    public void AddMissileAmmo(int ammo)
    {
        missileAmmo += ammo;
        UpdateMissileField();
    }

    public void AddMultiShotTime(float time)
    {
        multiShotTimer += time;
    }

    private void UpdateMultiShotField()
    {
        tripleShotField.text = Mathf.FloorToInt(multiShotTimer).ToString() + SPRITE_REFERENCE;
    }

    private Bullet GetFreeBullet()
    {
        foreach (Bullet bullet in bullets)
        {
            if (!bullet.isActiveAndEnabled)
            {
                return bullet;
            }
        }
        return null;
    }

    private Missile GetFreeMissile()
    {
        foreach (Missile missile in missiles)
        {
            if (!missile.isActiveAndEnabled && missileAmmo > 0)
            {
                return missile;
            }
        }
        return null;
    }

    private void ClearMultishotBullets()
    {
        for (int j = multishotBullets.Count - 1; j >= 0; j--) 
        {
            if (multishotBullets[j] != null)
                multishotBullets[j].gameObject.SetActive(false);
            multishotBullets.RemoveAt(j);
        }
    }

    private void FreeMultishotBullets()
    {
        for (int j = multishotBullets.Count - 1; j >= 0; j--)
        {
            if (multishotBullets[j] != null)
            multishotBullets.RemoveAt(j);
        }
    }

    public void SetBoltColor(Color color)
    {
        foreach(Bullet bullet in bullets)
        {
            bullet.setColor(color);
        }
    }

    public void SetBoltEmissionColor(Color color)
    {
        foreach (Bullet bullet in bullets)
        {
            bullet.setEmissionColor(color);
        }
    }

    public void SetFirerate(float firerate)
    {
        currentBoltFirerate = firerate;
    }

    public void SetMultishotAmount(int amount)
    {
        multiShotAmount = amount;
    }

    public void SetMultishotSpread(float spread)
    {
        multiShotSpread = spread;
    }

    public void ResetBoltColors()
    {
        foreach(Bullet bullet in bullets)
        {
            bullet.resetColors();
        }
    }

}
