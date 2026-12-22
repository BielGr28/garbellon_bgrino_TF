using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Event_Combat : GameEvent
{
    [Header("Spawn")]
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private List<WaveData> waves;
    [SerializeField] private float combatTimer;
    private bool hasTimeExpired;
    [Header("UI")]
    [SerializeField] private TMP_Text timerText;


    public override void StartEvent()
    {
        base.StartEvent();
        
        hasTimeExpired = false;
        awarenessTriggered = false;

        //UI
        timerText.gameObject.SetActive(true);

        StartCoroutine(CombatRoutine());
        StartCoroutine(CombatTimerRoutine());
    }

    private IEnumerator CombatRoutine()
    {           
        foreach (WaveData wave in waves)
        {
            //resets enemies horde detection on each wave
            awarenessTriggered = false;

            //Checks if combat time ended while theres more waves to be played
            if(hasTimeExpired)
            {
                ResetEvent();
                yield break;
            }

            //Enemy spawn sequence + avg enemy x spawn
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

            //Current wave state checker
            while (spawnedEnemies.Count > 0)
            {
                if(hasTimeExpired) //Checks time in current wave
                {
                    ResetEvent();
                    yield break;	
                }

                spawnedEnemies.RemoveAll(enemy => enemy == null);
                UpdateEnemyAwareness();

                yield return null;
            }

            float elapsed = 0f;
            while(elapsed < wave.delayBeforeNextWave)
            {
                if(hasTimeExpired) //Checks if time ends during waves cooldown
                {
                    ResetEvent();
                    yield break;	
                }
                elapsed += Time.deltaTime;

                yield return null;
            }
        }
        StopCoroutine(CombatTimerRoutine()); //Prevents timer to keep running
        timerText.gameObject.SetActive(false);

        CompleteEvent();
    }

    private IEnumerator CombatTimerRoutine()
    {
        float timer = combatTimer;

        while(timer > 0 && !isCompleted)
        {
            timer -= Time.deltaTime;
            timer = Mathf.Max(0f, timer);

            UpdateCombatTimer(timer);
            
            yield return null;
        }

        hasTimeExpired = true;
    }

    protected override void ResetEvent()
    {
        StopAllCoroutines();
        base.ResetEvent();

        spawnedEnemies.RemoveAll(enemy => enemy == null);
        foreach(EnemyLogic en in spawnedEnemies)
        {
            if(en!=null)
            {
                Enemy_Stats stats = en.GetComponent<Enemy_Stats>();
                stats.XP = 0; stats.Coins = 0; //No loot value
                stats.currentHealth = 0; //Makes enemies die
            }
        }
        spawnedEnemies.Clear();

        //UI
        timerText.gameObject.SetActive(false);

        //Disables cc so player can respawn on pos
        CharacterController playerCC = player.GetComponent<CharacterController>();
        playerCC.enabled = false;
        player.position = respawnPos;
        playerCC.enabled = true;
        //Reset player health
        PlayerHealth playerH = player.GetComponent<PlayerHealth>();
        playerH.currentHealth = playerH.maxHealth;
        playerH.currentShield = 0f;
        playerH.UpdateUI();
        
        eventActivator.ResetActivator();
    }

    #region UI    
    void UpdateCombatTimer(float currentTime)
    {
        timerText.text = "Time left: "+Mathf.CeilToInt(currentTime)+"s";
    }
    #endregion UI
}