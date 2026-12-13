using UnityEngine;

public class ProjectileLogic : MonoBehaviour
{
    private int projectileDamage;
    [SerializeField] private float speed;
    private Vector3 targetPosition;
    

    public void InitializeValues(int damage, Vector3 position)
    {
        projectileDamage = damage;
        targetPosition = position.normalized;
    }

    private void Update()
    {
        ProjectileMovement();
    }

    void ProjectileMovement()
    {
        transform.position += speed * Time.deltaTime * targetPosition;
    }

    private void OnTriggerEnter(Collider other) //COLISIONS
    {
        string tag = other.gameObject.tag;

        if(tag == "Player")
        {
            Debug.Log("Player Hitted!");

            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            playerHealth?.TakeDamage((float)projectileDamage);
            
            Destroy(gameObject);
        }
        else if (tag == "DefenseObjective")
        {
            DefenseObjective obj = other.GetComponent<DefenseObjective>();
            obj?.TakeDamage(projectileDamage);

            Destroy(gameObject);
        }
        else if(tag!="Enemy" && tag!="EventTrigger" && tag!="StoreZone" && tag!="Medkit" && tag!="Shield" && tag!="loot") 
        {
            //Everything projectile must go through
            Destroy(gameObject);
        }    
    }
}
