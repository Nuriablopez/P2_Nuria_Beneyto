using UnityEngine;
using UnityEngine.SceneManagement;
public class Health : MonoBehaviour
{
    [Header("Ajustes de Vida")]
    [SerializeField] private int life = 100; 
    
        [SerializeField] private bool isPlayer = false; 

    public void TakeDamage(int amount)
    {
        life -= amount; 
        Debug.Log(gameObject.name + " recibió daño. Vida actual: " + life);

        if (life <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isPlayer)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int GetLife()
    {
        return life;
    }
}