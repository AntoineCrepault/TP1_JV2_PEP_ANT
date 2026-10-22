using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private float lifetime = 15f;
    private float timer;

    void OnEnable()
    {
        timer = 0f;
        Debug.Log("Collectible activé : " + name, this);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= lifetime)
            gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.SetActive(false);
        }
    }
}
