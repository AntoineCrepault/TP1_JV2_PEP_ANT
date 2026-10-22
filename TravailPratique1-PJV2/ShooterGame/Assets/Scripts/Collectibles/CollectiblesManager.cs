
using UnityEngine;
using System.Collections.Generic;

public class CollectiblesManager : MonoBehaviour
{
    [SerializeField] private CollectiblePoolEntry[] collectiblePools;
    [SerializeField] private float verticalOffset;

    private List<Collectible> collectibles = new List<Collectible>();

    void Awake()
    {
        foreach (CollectiblePoolEntry entry in collectiblePools)
        {
            if (entry.prefab == null) continue;

            for (int i = 0; i < entry.amount; i++)
            {
                Collectible collectible = Instantiate(entry.prefab);
                collectible.gameObject.SetActive(false);
                collectibles.Add(collectible);
            }
        }
    }

    public void AlienDied(Transform alienTransform)
    {
        if (!ShouldDropCollectible()) return;

        Collectible collectible = GetRandomCollectible();

        if (collectible == null) return;

        collectible.transform.position = alienTransform.position;
        collectible.transform.position = collectible.transform.position + Vector3.up * verticalOffset;
        collectible.gameObject.SetActive(true);
    }

    bool ShouldDropCollectible()
    {
        return Random.Range(0, 5) == 3;
    }

    Collectible GetRandomCollectible()
    {
        if (collectibles.Count == 0) return null;

        int randomIndex = Random.Range(0, collectibles.Count);

        for (int i = 0; i < collectibles.Count; i++)
        {
            Collectible collectible = collectibles[randomIndex];

            if (!collectible.gameObject.activeSelf)
                return collectible;

            randomIndex++;

            if (randomIndex == collectibles.Count)
                randomIndex = 0;
        }

        return null;
    }
}
