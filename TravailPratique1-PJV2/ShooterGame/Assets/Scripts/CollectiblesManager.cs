using UnityEngine;
using System.Collections.Generic;

public class CollectiblesManager : MonoBehaviour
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
        if(!ShouldDropCollectible()) return;

        Collectible collectible = GetRandomCollectible();

        if (!collectible) return;

        collectible.transform.position = alienTransform.position;
        collectible.gameObject.SetActive(true);
    }

    bool ShouldDropCollectible()
    {
        if (Random.Range(0, 5) == 0) return true;
        else return false;
    }

    Collectible GetRandomCollectible()
    {
        int Randomindex = Random.Range(0, collectibles.Count);

        for (int i = 0; i < collectibles.Count; i++)
        {
            Collectible collectible = collectibles[Randomindex];

            if (!collectible.gameObject.activeSelf)
                return collectible;

            Randomindex++;

            if (Randomindex == collectibles.Count)
                Randomindex = 0;
        }

        return null;
    }
}