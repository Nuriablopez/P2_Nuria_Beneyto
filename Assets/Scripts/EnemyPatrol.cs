using UnityEngine;

// Heredamos de EnemyAI
public class EnemyPatrol : EnemyAI
{
    [Header("Ajustes de Patrulla")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float detectionRange = 10f; 

    private int currentPoint = 0;

    protected override void UpdateBehaviour()
    {
        if (player == null || agent == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectionRange) 
        {
            agent.SetDestination(player.position);
        }
        else 
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        agent.SetDestination(patrolPoints[currentPoint].position);

        if (Vector3.Distance(transform.position, patrolPoints[currentPoint].position) < 1f)
        {
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
        }
    }
}