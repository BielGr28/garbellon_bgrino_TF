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
    protected List<EnemyLogic> spawnedEnemies = new(); /*NEW*/
    protected bool awarenessTriggered;


    public virtual void StartEvent()
    {
        if (!canStartEvent)
        return;

        canStartEvent = false;
        isCompleted = false;

        CleanArena(); /*NEW*/
        
        eventArea?.LockArea();
        StartCoroutine(EventStartInfo()); /*NEW*/
    }

    protected virtual void CompleteEvent()
    {
        if (isCompleted)
        return;

        isCompleted = true;
        spawnedEnemies.Clear();
        StartCoroutine(EventSuccessInfo()); /*NEW*/

        eventArea?.UnlockArea();
        OnEventCompleted?.Invoke(this);
    }

    protected virtual void ResetEvent()
    {
        isCompleted = false;
        canStartEvent = true;
        StartCoroutine(EventFailInfo()); /*NEW*/
        eventArea?.UnlockArea();
    }

    protected virtual void UpdateEnemyAwareness()
    {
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
    
    void CleanArena() //Delets all prefab instantiated
    {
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
        currentEventText.text = eventName;

        yield return new WaitForSeconds(2);

        currentEventText.text = eventDescription;

        yield return new WaitForSeconds(3);
        
        currentEventText.gameObject.SetActive(false);
    }

    private IEnumerator EventSuccessInfo()
    {
        currentEventText.gameObject.SetActive(true);
        currentEventText.text = "¡EVENT COMPLETED!";

        yield return new WaitForSeconds(2);

        currentEventText.gameObject.SetActive(false);      
    }
    
    private IEnumerator EventFailInfo()
    {
        currentEventText.gameObject.SetActive(true);
        currentEventText.text = "¡EVENT FAILED!";
        
        yield return new WaitForSeconds(2);

        currentEventText.gameObject.SetActive(false);  
    }
    #endregion UI Text Info
}
