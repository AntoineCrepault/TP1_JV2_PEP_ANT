using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private static SoundManager instance;
    public static SoundManager Instance { get { return instance; } }
    [SerializeField] private AudioClip marineHurt;
    [SerializeField] private AudioClip marineDeath;
    public AudioClip MarineHurtClip { get { return marineHurt; } }
    public AudioClip MarineDeathClip { get { return marineDeath; } }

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