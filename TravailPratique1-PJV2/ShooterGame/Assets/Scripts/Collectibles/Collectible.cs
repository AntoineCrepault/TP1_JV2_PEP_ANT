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
            ApplyEffects(other.gameObject);
            gameObject.SetActive(false);
        }
    }

    protected virtual void ApplyEffects(GameObject player) //Appliquer un effet quelconque au joueur
    {

    }

    private void Spin()
    {

    }
}
