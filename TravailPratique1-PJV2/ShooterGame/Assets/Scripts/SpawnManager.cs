using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] Alien alien;
    [SerializeField] List<Portal> portals;
    [SerializeField] float spawnInterval = 2f;
    [SerializeField] int maxAliensAlive = 50;
    [SerializeField] int maxAlienSpawns = 500;
    Alien[] aliens;
    int alienSpawns;

    void Start()
    {
        collectiblesManager manager = FindFirstObjectByType<collectiblesManager>();
        if (manager == null)
        {
            Debug.LogError("Place a CollectiblesManager in the scene before starting the game.", this);
            return;
        }

        aliens = new Alien[maxAliensAlive];

        for (int i = 0; i < aliens.Length; i++)
        {
            aliens[i] = Instantiate(alien, transform);
            aliens[i].ConnectCollectiblesManager(manager);
            aliens[i].gameObject.SetActive(false);
        }

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (alienSpawns < maxAlienSpawns)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnAlien();
        }
    }

    void Update()
    {
    }

    void SpawnAlien()
    {
        Portal portal = GetRandomPortal();

        if (!portal) return;

        foreach (Alien alien in aliens)
        {
            if(!alien.isActiveAndEnabled)
            {
                alien.transform.position = portal.transform.position;
                alien.gameObject.SetActive(true);

                alienSpawns++; 
                return;
            }
        }

    }

    Portal GetRandomPortal()
    {
        for(int i = portals.Count - 1; i >= 0; i--)
        {
            if(!portals[i].isActiveAndEnabled || portals[i] == null)
            {
                portals.RemoveAt(i);
            }
        }

        if (portals.Count == 0)
            return null;

        int randomIndex = UnityEngine.Random.Range(0, portals.Count);
        return portals[randomIndex];
    }
}
