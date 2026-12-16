using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Event_Defense : GameEvent
{   
    [Header("Spawn")]
    [SerializeField] private List<EnemySpawner> spawners;
    [SerializeField] private int maxAliveEnemies = 10;
    [SerializeField] private float spawnInterval = 2f;
    [Header("Defense")]
    [SerializeField] private float defenseDuration = 60f;
    [SerializeField] private DefenseObjective defenseObjective;
    private bool isObjectiveDestroyed;
    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text defenseTimerText;


    public override void StartEvent()
    {
        base.StartEvent();

        //UI
        healthSlider.gameObject.SetActive(true); healthText.gameObject.SetActive(true);
        defenseTimerText.gameObject.SetActive(true);
        
        defenseObjective.OnObjectiveDestroyed += HandleObjectiveDestroyed;
        defenseObjective.ResetHealthOnFail();

        StartCoroutine(DefenseRoutine());
    }

    private IEnumerator DefenseRoutine()
    {
        awarenessTriggered = false; 

        StartCoroutine(SpawnRoutine());

        //Event state check
        float timer = defenseDuration;
        while (timer > 0f)
        {
            if (isObjectiveDestroyed)
            {
                ResetEvent();
                yield break;
            }
            
            timer -= Time.deltaTime;

            UpdateEnemyAwareness();
            UpdateHealthBar();
            UpdateDefenseTimer(timer);

            yield return null;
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

        //UI 
        healthSlider.gameObject.SetActive(false); healthText.gameObject.SetActive(false);
        defenseTimerText.gameObject.SetActive(false);

        CompleteEvent();
    }

    private IEnumerator SpawnRoutine()
    {
        int currentSpawnerIndex = 0;
        while (!isCompleted)
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null); //Clears empty slots
            if(spawnedEnemies.Count < maxAliveEnemies)
            {
                EnemySpawner currentSpawner = spawners[currentSpawnerIndex];
                currentSpawner.SpawnDefenseEnemy(spawnedEnemies, defenseObjective.transform);
            }

            currentSpawnerIndex++;
            if (currentSpawnerIndex >= spawners.Count)
            {
                currentSpawnerIndex = 0;
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void HandleObjectiveDestroyed()
    {
        isObjectiveDestroyed = true;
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
        isObjectiveDestroyed = false;

        //UI
        healthSlider.gameObject.SetActive(false); healthText.gameObject.SetActive(false);
        defenseTimerText.gameObject.SetActive(false);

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
    void UpdateHealthBar() 
    {
        if(healthSlider != null && healthText != null )
        {
            healthSlider.value = (float)defenseObjective.currentHealth / defenseObjective.maxHealth;
            healthText.text = defenseObjective.currentHealth+"/"+defenseObjective.maxHealth;
            fillImage.color = Color.Lerp(Color.red, Color.green, (float)defenseObjective.currentHealth / defenseObjective.maxHealth);
        }
    }
    
    void UpdateDefenseTimer(float currentTime)
    {
        defenseTimerText.text = "Defend: "+Mathf.CeilToInt(currentTime)+"s";
    }
    #endregion UI
}