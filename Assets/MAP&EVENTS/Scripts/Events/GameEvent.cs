using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameEvent : MonoBehaviour
{
    [Header("Event info")]
    [SerializeField] private string eventName;
    [SerializeField] private string eventDescription;
    [SerializeField] private TextMeshProUGUI currentEventText;
    [Header("Event State")]
    public bool canStartEvent {get; set;}
    public bool isCompleted { get; protected set; }
    public event Action<GameEvent> OnEventCompleted;
    [Header("Event References")]
    [SerializeField] protected EventArea eventArea;
    [SerializeField] protected EventActivator eventActivator;
    protected List<EnemyLogic> spawnedEnemies = new();
    protected bool awarenessTriggered;
    [Header("General References")]
    protected Transform player;
    [SerializeField] protected Transform playerRespawn;
    protected Vector3 respawnPos;
    protected int snapshotCoins;
    protected ResourceManager resourceManager;


    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        respawnPos = new Vector3(playerRespawn.position.x, playerRespawn.position.y, playerRespawn.position.z);
        resourceManager = GameObject.Find("ResourceManager").GetComponent<ResourceManager>();
    }

    public virtual void StartEvent()
    {
        if (!canStartEvent)
        return;

        StartCoroutine(EventStartInfo());

        canStartEvent = false;
        isCompleted = false;
        snapshotCoins = resourceManager.TotalRunCoins(); //Stores current coin value 

        CleanArena();
        eventArea?.LockArea();
    }

    protected virtual void CompleteEvent()
    {
        if (isCompleted)
        return;

        StartCoroutine(EventSuccessInfo());

        isCompleted = true;
        spawnedEnemies.Clear();

        eventArea?.UnlockArea();
        OnEventCompleted?.Invoke(this);
    }

    protected virtual void ResetEvent()
    {
        StartCoroutine(EventFailInfo());

        isCompleted = false;
        canStartEvent = true;
        resourceManager.EventResetCoins(snapshotCoins);//On event fail restores player coins 

        eventArea?.UnlockArea();
    }

    protected virtual void UpdateEnemyAwareness()
    {
        //Enemy horde vision. One enemy of type onEvent detected player, all does
        if (!awarenessTriggered)
        {
            foreach (EnemyLogic enemy in spawnedEnemies)
            {
                if (enemy == null)
                continue;

                if (enemy.awarenessType == GameplayAwareness.OnEvent && enemy.HasDetectedPlayer)
                {
                    awarenessTriggered = true;

                    foreach (EnemyLogic en in spawnedEnemies)
                    {
                        if (en == null)
                        continue;

                        if (en.awarenessType == GameplayAwareness.OnEvent)
                        {
                            en.OnEventVisionTriggered();
                        }
                    }
                    break;
                }
            }
        }
    }
    
    void CleanArena()
    {
        //Delets all prefab instantiated
        GameObject bin = GameObject.FindGameObjectWithTag("bin");

        if(bin==null)
        { Debug.Log("*No bin assigned"); return; }

        foreach(Transform inBin in bin.transform)
        {
            Destroy(inBin.gameObject);
        }
    }

    #region UI Text Info
    private IEnumerator EventStartInfo()
    {
        currentEventText.gameObject.SetActive(true);
        currentEventText.color = Color.white;
        currentEventText.text = eventName;

        yield return new WaitForSeconds(2);

        currentEventText.text = eventDescription;

        yield return new WaitForSeconds(3);
        
        currentEventText.gameObject.SetActive(false);
    }

    private IEnumerator EventSuccessInfo()
    {
        currentEventText.gameObject.SetActive(true);
        currentEventText.color = Color.green;
        currentEventText.text = "¡EVENT COMPLETED!";

        yield return new WaitForSeconds(2);

        currentEventText.gameObject.SetActive(false);      
    }
    
    private IEnumerator EventFailInfo()
    {
        currentEventText.gameObject.SetActive(true);
        currentEventText.color = Color.red;
        currentEventText.text = "¡EVENT FAILED!";
        
        yield return new WaitForSeconds(2);

        currentEventText.gameObject.SetActive(false);  
    }
    #endregion UI Text Info
}
