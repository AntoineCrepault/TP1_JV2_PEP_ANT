using UnityEngine;

public abstract class Collectible : MonoBehaviour
{
    [SerializeField] private float lifetime = 15f;
    private float timer;

    void OnEnable()
    {
        timer = 0f;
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
            applyEffects(other.gameObject);
            gameObject.SetActive(false);
        }
    }

    protected virtual void applyEffects(GameObject player) //Appliquer un effet X au joueur
    {

    }
}
