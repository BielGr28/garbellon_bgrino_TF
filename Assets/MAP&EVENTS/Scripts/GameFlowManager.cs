using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [SerializeField] private List<GameEvent> events;
    private int currentEventIndex = -1;
    [SerializeField] private GameObject gameCompletedPanel;


    private void Start()
    {
        gameCompletedPanel.SetActive(false);

        foreach (GameEvent gameEvent in events)
        {
            gameEvent.OnEventCompleted += HandleEventCompleted;
        }

        StartNextEvent();
    }

    private void StartNextEvent()
    {
        currentEventIndex++;

        if (currentEventIndex >= events.Count)
        {
            GameCompleted();
            return;
        }

        events[currentEventIndex].canStartEvent = true;
    }

    private void HandleEventCompleted(GameEvent completedEvent)
    {
        completedEvent.OnEventCompleted -= HandleEventCompleted;

        StartNextEvent();
    }

    private void GameCompleted()
    {
        Debug.Log("PARTIDA COMPLETADA");
        gameCompletedPanel.SetActive(true);
    }
}