using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Event_CaptureZone : GameEvent
{
    [Header("References")]
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int startMaxEnemies = 6;
    [SerializeField] private int endMaxEnemies = 12;
    private List<EnemyLogic> spawnedEnemies = new();
    private Coroutine spawnRoutine;
    [Header("Capture")]
    [SerializeField] private float captureTime = 20f;
    private bool isPlayerInside;
    private float currentProgress;
    [Header("VFX")]
    [SerializeField] private GameObject captureAreaVFX;
    private GameObject activeAreaVFX;
    [Header("UI")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressText;
    

    public override void StartEvent()
    {
        base.StartEvent();

        currentProgress = 0;

        activeAreaVFX = Instantiate(captureAreaVFX, transform.position, Quaternion.identity, transform);

        spawnRoutine = StartCoroutine(CaptureSpawn());
        StartCoroutine(Capture());
    }

    private IEnumerator Capture()
    {
        //UI
        progressBar.gameObject.SetActive(true); progressText.gameObject.SetActive(true);

        while (currentProgress < captureTime)
        {
            //UI
            progressBar.value = currentProgress / captureTime;
            progressText.text = $"{progressBar.value * 100f:0}%";

            if (isPlayerInside)
            {
                currentProgress += Time.deltaTime; 
            }
            else
            {
                currentProgress -= Time.deltaTime/4;
                currentProgress = Mathf.Clamp(currentProgress, 0, captureTime);
            }
            yield return null;
        }

        //On capture successfull > Stop Infinite Enemy Spawn
        if(spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }

        //"Kill" event enemies + drop 1/2 loot
        foreach(EnemyLogic enemy in spawnedEnemies)
        {
            if(enemy != null)
            {
                Enemy_Stats stats = enemy.GetComponent<Enemy_Stats>();
                stats.XP = Mathf.RoundToInt(stats.XP/2);
                stats.Coins = Mathf.Max(1, Mathf.RoundToInt(stats.XP/2));
                stats.currentHealth = 0;

                /*enemy.GetComponent<Enemy_Stats>().currentHealth = 0; 
                enemy.GetComponent<Enemy_Stats>().XP = Mathf.RoundToInt(enemy.GetComponent<Enemy_Stats>().XP/2);
                enemy.GetComponent<Enemy_Stats>().Coins = Mathf.Max(1, Mathf.RoundToInt(enemy.GetComponent<Enemy_Stats>().Coins/2));*/
            }
        }
        spawnedEnemies.Clear();
        Destroy(activeAreaVFX);

        //UI
        progressBar.gameObject.SetActive(false); progressText.gameObject.SetActive(false);

        CompleteEvent();
    }

    private IEnumerator CaptureSpawn()
    {
        if (spawners == null || spawners.Count == 0) 
        {
            Debug.LogWarning("No spawners assigned.");
        }

        while(!IsCompleted)
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);

            float normalizedProgress = currentProgress / captureTime;
            //Increases maxAliveEnemies based on capture progress
            int currentMaxEnemies = Mathf.RoundToInt(Mathf.Lerp(startMaxEnemies, endMaxEnemies, normalizedProgress));

            if(spawnedEnemies.Count < currentMaxEnemies)
            {
                EnemySpawner selectedSpawn = spawners[Random.Range(0, spawners.Count)];
                selectedSpawn.SpawnSingleEnemy(spawnedEnemies);
            }
            yield return new WaitForSeconds(spawnInterval);
        }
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
