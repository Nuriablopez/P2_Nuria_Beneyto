using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Interfaz de Victoria")]

    [SerializeField] private GameObject panelVictoria; 

    private bool juegoTerminado = false;

    private void Start()
    {
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(false);
        }
    }

    private void Update()
    {
        if (juegoTerminado) return;

        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemy");

       
        if (enemigos.Length == 0 && Time.timeSinceLevelLoad > 1f) 
        {
            GanarJuego();
        }
    }

    private void GanarJuego()
    {
        juegoTerminado = true;
        Debug.Log("¡Victoria detectada por el GameManager!");

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }

    
        Cursor.lockState = CursorLockMode.None;
    }
}