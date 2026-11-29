using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages waves / And combat flow
/// </summary>

public class Event_Combat : GameEvent
{
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private int totalEnemies = 20;
    [SerializeField] private float spawnInterval = 2f;

    private List<EnemyLogic> spawnedEnemies = new();


    public override void StartEvent()
    {
        base.StartEvent();
        
        StartCoroutine(CombatRoutine());
    }

    private IEnumerator CombatRoutine()
    {
        /*
        //Set Enemies Per Spawn
        int enemiesPerSpawner = totalEnemies / spawners.Count;
        int remainder = totalEnemies % spawners.Count;

        List<Coroutine> routines = new();

        for (int i = 0; i < spawners.Count; i++)
        {
            int amount = enemiesPerSpawner;

            if (i < remainder)
            {
                amount++;
            }
            routines.Add(StartCoroutine(spawners[i].SpawnOverTime(amount,spawnInterval,spawnedEnemies)));
            
        }
        foreach (Coroutine routine in routines)
        {
            yield return routine;
        }

        yield return new WaitUntil( ()=>
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);
            return spawnedEnemies.Count == 0;
        });        
        CompleteEvent();*/
    
        int spawnedCount = 0;
        int currentSpawnerIndex = 0;

        while (spawnedCount < totalEnemies)
        {
            EnemySpawner currentSpawner = spawners[currentSpawnerIndex];
            currentSpawner.SpawnSingleEnemy(spawnedEnemies);

            spawnedCount++;
            currentSpawnerIndex++;

            if (currentSpawnerIndex >= spawners.Count)
            {
                currentSpawnerIndex = 0;
            }

            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitUntil(() =>
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);

            return spawnedEnemies.Count == 0;
        });

        CompleteEvent();
    }
}