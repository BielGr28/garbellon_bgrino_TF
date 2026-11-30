using UnityEngine;

public class EnemyHead_Detection : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        CharacterController controller = collision.collider.gameObject.GetComponentInParent<CharacterController>();
        
        if(controller != null)
        {
            Debug.Log("CONTROLLER");
            PlayerController  player = controller.GetComponentInChildren<PlayerController>();
            player._verticalVelocity = Mathf.Sqrt(player.JumpHeight * -4f * player.Gravity);
        }
        else
        {
            Debug.Log("CANT FIND CONTOLLER");
        }
    }

   /* void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.tag);
        FirstPersonController controller = collision.gameObject.GetComponent<FirstPersonController>();
        if(controller != null)
        {
            controller._verticalVelocity =  Mathf.Sqrt(controller.JumpHeight * -2f * controller.Gravity);
        }
        else
        {
            Debug.LogWarning("no controller detected");
        }
        //collision.gameObject.GetComponent<FirstPersonController>()._verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
    }*/
}

