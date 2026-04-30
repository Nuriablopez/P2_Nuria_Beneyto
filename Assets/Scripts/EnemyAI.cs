using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] protected NavMeshAgent agent; 
    [SerializeField] protected Transform player;
    [SerializeField] protected Animator anim; 

    [Header("Ajustes de Daño")]
    [SerializeField] protected int damageToPlayer = 20; 

    protected virtual void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    protected virtual void Update()
    {
        UpdateBehaviour();

        if (anim != null && agent != null)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    protected virtual void UpdateBehaviour()
    {
        if (player != null && agent != null)
        {
            agent.SetDestination(player.position);
        }
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageToPlayer);
            }
        }
    }
}