using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [SerializeField] private List<GameEvent> events;
    private int currentEventIndex = -1;
    [SerializeField] private GameObject gameCompletedPanel;
    private GameObject player;


    private void Start()
    {
        gameCompletedPanel.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");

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

        //Logic
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        player.GetComponent<AudioSource>().Pause();
        player.GetComponent<PlayerController>().enabled = false;
        player.GetComponent<PlayerUI_Controller>().enabled = false;
        player.GetComponent<CameraController>().enabled = false;
        player.GetComponentInChildren<WeaponController>().enabled = false;
        player.GetComponentInChildren<WeaponController>().weapon._audioSource.Pause();
    }
}