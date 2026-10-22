using UnityEngine;
using System.Collections.Generic;

public class collectiblesManager : MonoBehaviour
{
    [SerializeField] private Collectible ammoPrefab;
    [SerializeField] private Collectible healthPrefab;
    [SerializeField] private Collectible shootBoostPrefab;

    [SerializeField] private int collectibleAmount = 30;

    private List<Collectible> collectibles = new List<Collectible>();

    void Awake()
    {
        for (int i = 0; i < collectibleAmount/3 ; i++)
        {
            collectibles.Add(Instantiate(ammoPrefab));
            collectibles.Add(Instantiate(healthPrefab));
            collectibles.Add(Instantiate(shootBoostPrefab));
        }

        foreach (Collectible collectible in collectibles)
        {
            collectible.gameObject.SetActive(false);
        }
    }

    public void AlienDied(Transform alienTransform)
    {
        Collectible collectible = GetRandomCollectible();

        Debug.Log("Alien died");

        if (!collectible) return;

        collectible.transform.position = alienTransform.position;
        collectible.gameObject.SetActive(true);
    }

    Collectible GetRandomCollectible()
    {
        if (collectibles.Count == 0)
            return null;

        int randomIndex = Random.Range(0, collectibles.Count);

        for (int i = 0; i < collectibles.Count; i++)
        {
            Collectible collectible = collectibles[(randomIndex + i) % collectibles.Count];

            if (collectible != null && !collectible.gameObject.activeSelf)
                return collectible;
        }
        return null;
    }
}