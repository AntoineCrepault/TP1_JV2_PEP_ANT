using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] Alien alien;
    [SerializeField] List<Portal> portals;
    [SerializeField] float spawnInterval = 2f;
    [SerializeField] int maxAliensAlive = 50;
    [SerializeField] int maxAlienSpawns = 500;
    [SerializeField] CollectiblesManager collectiblesManager;
    [SerializeField] GameObject spaceMarine;
    [SerializeField] UnityEvent stageCleared;
    Alien[] aliens;
    int alienSpawns;

    void Start()
    {
        aliens = new Alien[maxAliensAlive];

        for (int i = 0; i < aliens.Length; i++)
        {
            aliens[i] = Instantiate(alien, transform);
            aliens[i].AddListener(collectiblesManager);
            aliens[i].SetGoal(spaceMarine);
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
        checkStage();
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

    private void checkStage()
    {

        foreach (Portal portal in portals)
        {
            if (portal.isActiveAndEnabled) return;
        }

        foreach (Alien alien in aliens)
        {
            if (alien.isActiveAndEnabled) return;
        }

        stageCleared.Invoke();
    }
}
