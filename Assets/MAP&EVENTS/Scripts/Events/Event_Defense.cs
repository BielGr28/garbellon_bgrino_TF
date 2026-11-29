using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Event_Defense : GameEvent
{   
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private List<WaveData> waves;
    
    private List<EnemyLogic> spawnedEnemies = new();


    public override void StartEvent()
    {
        base.StartEvent();

        StartCoroutine(DefenseRoutine());
    }

    private IEnumerator DefenseRoutine()
    {
        //Set Enemies Per Spawn
        foreach (WaveData wave in waves)
        {
            int enemiesPerSpawner = wave.enemyCount / spawners.Count;
            int remainder = wave.enemyCount % spawners.Count;

            List<Coroutine> routines = new();

            for (int i = 0; i < spawners.Count; i++)
            {
                int amount = enemiesPerSpawner;

                if (i < remainder)
                {                
                    amount++;
                }
                routines.Add(StartCoroutine(spawners[i].SpawnWave(amount,wave.spawnDelay,spawnedEnemies)));
            }

            foreach (Coroutine routine in routines)
            {
                yield return routine;
            }

            yield return new WaitUntil(() =>
            {
                spawnedEnemies.RemoveAll(enemy => enemy == null);

                return spawnedEnemies.Count == 0;
            });

            yield return new WaitForSeconds(wave.delayBeforeNextWave);
        }

        CompleteEvent();
    }
}
