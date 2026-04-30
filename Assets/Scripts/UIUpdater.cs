using UnityEngine;
using TMPro; // Librería obligatoria para usar TextMeshPro[cite: 2]

public class UIUpdater : MonoBehaviour
{
    [Header("Elementos de la Interfaz")]

    [SerializeField] private TextMeshProUGUI textoVida; 
    [SerializeField] private TextMeshProUGUI textoEnemigos;

    [Header("Referencias del Jugador")]
    [SerializeField] private Health playerHealth; 

    private void Update()
    {
        if (playerHealth != null && textoVida != null)
        {
            textoVida.text = "Vida: " + playerHealth.GetLife(); 
        }

        if (textoEnemigos != null)
        {
            GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemy");
            
            textoEnemigos.text = "Enemigos: " + enemigos.Length;
        }
    }
}