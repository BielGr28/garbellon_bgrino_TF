using UnityEngine;

public class EventActivator : MonoBehaviour
{
    [Header("Event which would be activated")]
    [SerializeField] private GameEvent gameEvent;
    private bool activated;

    private void OnTriggerEnter(Collider other)
    {
        if(activated)
        return;

        if(!other.CompareTag("Player") )
        return;

        if(!gameEvent.canStartEvent)
        return;

        activated = true;
        gameEvent.StartEvent();

        GetComponent<Collider>().enabled = false;
    }

    public void ResetActivator()
    {
        activated = false;
        GetComponent<Collider>().enabled = true;
    }
}
