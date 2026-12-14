using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages waves / And combat flow
/// </summary>

public class Event_Combat : GameEvent
{
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private List<WaveData> waves;


    public override void StartEvent()
    {
        base.StartEvent();
        
        StartCoroutine(CombatRoutine());
    }

    private IEnumerator CombatRoutine()
    {   
        foreach (WaveData wave in waves)
        {
            awarenessTriggered = false; //resets enemies horde detection on each wave

            ///Enemy spawn sequence + avg enemy x spawn
            List<Coroutine> routines = new();
            int enemiesPerSpawner = wave.enemyCount / spawners.Count;
            int remainder = wave.enemyCount % spawners.Count;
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

            ///Event State checker
            while (spawnedEnemies.Count > 0)
            {
                spawnedEnemies.RemoveAll(enemy => enemy == null);
                UpdateEnemyAwareness();

                yield return null;
            }
            yield return new WaitForSeconds(wave.delayBeforeNextWave);
        }
        CompleteEvent();
    }
}