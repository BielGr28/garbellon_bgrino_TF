using UnityEngine;
using UnityEngine.AI;

public abstract class EnemyLogic : MonoBehaviour
{
    [Header("References")]
    [SerializeField]protected Transform player;
    [SerializeField]protected Collider playerCollider;
    protected NavMeshAgent agent;
    protected Enemy_Stats stats;
    public Animator animator;
    public AudioSource audioSource;
    public GameObject mesh;
    [Header("Enemy Rol")]
    public EnemyRol rol; /*NEW*/
    protected Transform targetObjective; /*NEW*/   
    public bool hasObjective => targetObjective != null; /*NEW*/
    [Header ("Detection")]
    public GameplayAwareness awarenessType; /*NEW*/
    public bool HasDetectedPlayer { get; protected set; } /*NEW*/
    public float viewAngle = 120f;
    public LayerMask obstacleLayer;
    public float distanceToPlayer { get; private set; }
    public bool isInAttackRange => distanceToPlayer <= stats.attackRange; 
    [Header("Visuals")]
    public ParticleSystem[] effects;
    [Header("SFX")]
    [SerializeField] protected AudioClip audioActivation;   


    protected virtual void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerCollider = player.GetComponentInChildren<Collider>();
        
        stats = GetComponent<Enemy_Stats>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponentInChildren<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
    }
    
    private void Update()
    {
        if(rol == EnemyRol.Standard)
        {
            distanceToPlayer = Vector3.Distance(transform.position, player.position); //Distance between Enemy & Player
            UpdateVision();
        }
    }


    #region Detection
    private void UpdateVision() //Enemy detects player based on range + if it can be seen
    {
        //Out vision range
        if(distanceToPlayer > stats.detectionRange)
        return;

        Vector3 directionToPlayer = (player.position - transform.position).normalized;

        //Check FOV
        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if(angle > viewAngle * 0.5f)
        return;

        //Check Obstacles
        Vector3 eyePos = transform.position + Vector3.up;

        if(!Physics.Raycast(eyePos, directionToPlayer, distanceToPlayer, obstacleLayer))
        {
            HasDetectedPlayer = true; /*NEW*/
        }
    }

    public void OnEventVisionTriggered() //Enemy detects player based on event activation /*NEW*/
    {
        HasDetectedPlayer = true;
    }

    protected void FaceDirection(Vector3 direction) //Enemy look towards any target type
    {
        direction.y = 0;

        if(direction == Vector3.zero)
        return;
        
        Quaternion targetRot = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 5f * Time.deltaTime);
    }

    public void FaceTarget() //Enemy looks towards target based on rol
    {
        if(rol == EnemyRol.ObjectiveAttacker)
        {
            if(targetObjective == null)
            return;
            
            FaceDirection(targetObjective.position - transform.position);
        }
        else if(rol == EnemyRol.Standard)
        {
            FaceDirection(player.position - transform.position);
        }
    }

    private void OnDrawGizmosSelected() //Visual assist
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, stats.detectionRange);
    
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, stats.attackRange);
        }
    }
    
    public bool IsInObjectiveAttackRange //Gets distance to defense objective /*NEW*/
    {
        get
        {
            if (targetObjective == null)
            return false;

            return Vector3.Distance(transform.position,targetObjective.position)<= stats.attackRange;
        }
    }
    public void SetTargetObjective(Transform objective) //Called in event, sets target to objectiveAttacker rol /*NEW*/
    {
        targetObjective = objective;
    }
    #endregion Detection


    #region States Logics
    public abstract void IdleLogic();
    public abstract void ChaseLogic();
    public abstract void AttackLogic();

    public virtual void OnEnterChase(){} //Set basic stats for chase as charges left, state, animation, etc
    public virtual bool CanTransitToAttack() 
    { 
        if(rol == EnemyRol.Standard) /*NEW*/
        {
            return isInAttackRange;
        } 
        return IsInObjectiveAttackRange;
    }
    #endregion State Logics
}

public enum EnemyRol /*NEW*/
{
    Standard,
    ObjectiveAttacker
}

public enum GameplayAwareness /*NEW*/
{
    Individual,
    OnEvent
}