using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Event_CaptureZone : GameEvent
{
    [Header("Spawn")]
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int startMaxEnemies = 6;
    [SerializeField] private int endMaxEnemies = 12;
    private Coroutine spawnRoutine;
    [Header("Capture")]
    [SerializeField] private float captureTime = 20f;
    private bool isPlayerInside;
    private float currentProgress;
    [SerializeField] private float failTriggerProgress; //When reached this progress player can fail
    private bool hasFailTriggered;
    [Header("VFX")]
    [SerializeField] private GameObject captureAreaVFX;
    private GameObject activeAreaVFX;
    [Header("UI")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text infoText;


    public override void StartEvent()
    {
        base.StartEvent();

        currentProgress = 0;
        hasFailTriggered = false;
        isPlayerInside = false;
        awarenessTriggered = false;

        activeAreaVFX = Instantiate(captureAreaVFX, transform.position, Quaternion.identity, transform);

        //UI
        progressBar.gameObject.SetActive(true); progressText.gameObject.SetActive(true);
        infoText.gameObject.SetActive(true);

        spawnRoutine = StartCoroutine(CaptureSpawn());
        StartCoroutine(Capture());
    }

    private IEnumerator Capture()
    {
        infoText.text = "Reach 100% to complete it";

        //Capture Logic
        while (currentProgress < captureTime)
        {
            //UI
            progressBar.value = currentProgress / captureTime;
            progressText.text = $"{progressBar.value * 100f:0}%";

            //Capture progress
            if (isPlayerInside)
            {
                currentProgress += Time.deltaTime; 
            }
            else
            {
                currentProgress -= Time.deltaTime/2;
                currentProgress = Mathf.Clamp(currentProgress, 0, captureTime);
            }

            if(FailTriggered())
            {
                yield break;
            }

            yield return null;
        }

        //On capture successfull > Stop Infinite Enemy Spawn
        if(spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }

        //"Kill" event enemies + drop 1/2 loot
        spawnedEnemies.RemoveAll(enemy => enemy == null);
        foreach(EnemyLogic enemy in spawnedEnemies)
        {
            if(enemy != null)
            {
                Enemy_Stats stats = enemy.GetComponent<Enemy_Stats>();
                stats.XP = Mathf.RoundToInt(stats.XP/2);
                stats.Coins = Mathf.Max(1, Mathf.RoundToInt(stats.XP/2));
                stats.currentHealth = 0;
            }
        }
        spawnedEnemies.Clear();
        Destroy(activeAreaVFX);

        //UI
        progressBar.gameObject.SetActive(false); progressText.gameObject.SetActive(false);
        infoText.gameObject.SetActive(false);

        CompleteEvent();
    }

    private IEnumerator CaptureSpawn()
    {
        if (spawners == null || spawners.Count == 0) 
        {
            Debug.LogWarning("No spawners assigned.");
        }   
        
        awarenessTriggered = false;

        while(!isCompleted)
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);
            UpdateEnemyAwareness();

            //Increases maxAliveEnemies based on capture progress
            float normalizedProgress = currentProgress / captureTime;
            int currentMaxEnemies = Mathf.RoundToInt(Mathf.Lerp(startMaxEnemies, endMaxEnemies, normalizedProgress));
            
            if(spawnedEnemies.Count < currentMaxEnemies)
            {
                EnemySpawner selectedSpawn = spawners[Random.Range(0, spawners.Count)];
                selectedSpawn.SpawnSingleEnemy(spawnedEnemies);
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private bool FailTriggered()
    {
        if (!hasFailTriggered && currentProgress >= failTriggerProgress)
        {
            hasFailTriggered = true;
            infoText.text = "Don't let it go back to 0%";
        }

        if (hasFailTriggered && currentProgress <= 0f)
        {
            ResetEvent();
            return true;
        }

        return false;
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
        progressBar.gameObject.SetActive(false); progressText.gameObject.SetActive(false);
        infoText.gameObject.SetActive(false);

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

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }
}
