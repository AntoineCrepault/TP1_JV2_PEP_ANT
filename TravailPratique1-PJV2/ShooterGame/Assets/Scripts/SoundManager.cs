using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;
    public static SoundManager Instance { get { return instance; } }
    [SerializeField] private AudioClip marineHurt;
    [SerializeField] private AudioClip marineDeath;
    [SerializeField] private AudioClip missile;
    [SerializeField] private AudioClip shoot;
    [SerializeField] private AudioClip powerShot;
    [SerializeField] private AudioClip boostSpawn;
    [SerializeField] private AudioClip boostCollected;

    public AudioClip MarineHurtClip { get { return marineHurt; } }
    public AudioClip MarineDeathClip { get { return marineDeath; } }
    public AudioClip MissileClip { get { return missile; } }
    public AudioClip ShootClip { get { return shoot; } }
    public AudioClip PowerShotClip { get { return powerShot; } }
    public AudioClip BoostSpawnClip { get { return boostSpawn; } }
    public AudioClip BoostCollectedClip { get { return boostCollected; } }


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
}