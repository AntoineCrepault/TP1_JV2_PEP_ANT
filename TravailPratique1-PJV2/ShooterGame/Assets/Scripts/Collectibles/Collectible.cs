using UnityEngine;
using System.Collections;

public abstract class Collectible : MonoBehaviour
{
    [SerializeField] private float lifetime = 15f;

    AudioSource collectibleSound;
    private Renderer[] renderers;
    private Collider[] colliders;

    private float timer;

    private IEnumerator CollectedSound()
    {
        collectibleSound.PlayOneShot(SoundManager.Instance.BoostCollectedClip);

        foreach (Renderer renderer in renderers)
            renderer.enabled = false;

        foreach (Collider collider in colliders)
            collider.enabled = false;

        while (collectibleSound.isPlaying)
            yield return null;

        gameObject.SetActive(false);
    }

    private void Awake()
    {
        collectibleSound = GetComponent<AudioSource>();
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
    }

    void OnEnable()
    {
        timer = 0f;
        collectibleSound.PlayOneShot(SoundManager.Instance.BoostSpawnClip);
        foreach (Renderer renderer in renderers)
            renderer.enabled = true;

        foreach (Collider collider in colliders)
            collider.enabled = true;
    }

    protected virtual void Update()
    {
        timer += Time.deltaTime;

        if (timer >= lifetime)
            gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ApplyEffects(other.gameObject);
            StartCoroutine(CollectedSound());
        }
    }

    protected virtual void ApplyEffects(GameObject player) //Appliquer un effet quelconque au joueur
    {

    }

    private void Spin()
    {

    }
}
