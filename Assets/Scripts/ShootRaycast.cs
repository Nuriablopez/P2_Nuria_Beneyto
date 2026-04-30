using UnityEngine;

public class ShootRaycast : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    [SerializeField] private float fireRate = 0.5f; 
    [SerializeField] private float weaponRange = 50f; 

    [Header("Referencias")]
    [SerializeField] private Transform originShoot; 

    private float nextFireTime = 0f; 

    private void Update()
    {
       
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            
            Shoot();
        }
    }

    private void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(originShoot.position, originShoot.forward, out hit, weaponRange))
        {
            Debug.Log("He impactado a: " + hit.transform.name);

            Health targetHealth = hit.transform.GetComponent<Health>();
            
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(25);
            }
        }
    }
}