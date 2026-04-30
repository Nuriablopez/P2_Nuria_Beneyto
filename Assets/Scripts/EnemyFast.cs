using UnityEngine;
public class EnemyFast : EnemyAI
{
    [Header("Ajustes de Velocidad")]
    [SerializeField] private float fastSpeed = 7f; 

    protected override void Start()
    {
        base.Start();
        
        if (agent != null)
        {
            agent.speed = fastSpeed;
        }
    }
}