using UnityEngine;

public class GunAim : MonoBehaviour
{
    [Header("Posiciones")]
    [SerializeField] private Vector3 hipPosition = new Vector3(0.5f, -0.4f, 1f); 
   
    [SerializeField] private Vector3 aimPosition = new Vector3(0f, -0.3f, 0.8f); 
    
    [Header("Ajustes de Apuntado")]
    [SerializeField] private float aimSpeed = 10f; 
    [SerializeField] private Camera playerCamera; 
    [SerializeField] private float normalFOV = 60f;
    [SerializeField] private float aimFOV = 40f;
   
    private bool isAiming = false; 

    private void Update()
    {
        
        if (Input.GetButton("Fire2"))
        {
            isAiming = true;
        }
        else
        {
            isAiming = false;
        }

        
        Vector3 targetPosition = isAiming ? aimPosition : hipPosition;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * aimSpeed);

        if (playerCamera != null)
        {
            float targetFOV = isAiming ? aimFOV : normalFOV;
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * aimSpeed);
        }
    }
}