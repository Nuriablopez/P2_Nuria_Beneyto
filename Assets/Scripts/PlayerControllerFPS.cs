using UnityEngine;

public class PlayerControllerFPS : MonoBehaviour
{
   
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float mouseSensitivity = 2f;
    
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Animator anim;

    private Rigidbody rb;
    private float verticalLookRotation = 0f;
    private bool suelo = false; 

    private void Start()
    {
        
        rb = GetComponent<Rigidbody>();
        
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

       
        transform.Rotate(Vector3.up * mouseX);

        verticalLookRotation -= mouseY;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f);
        cameraPivot.localRotation = Quaternion.Euler(verticalLookRotation, 0f, 0f);

       
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        
        Vector3 moveDir = transform.right * h + transform.forward * v;

      
        Vector3 velocidadFinal = new Vector3(moveDir.x * speed, rb.linearVelocity.y, moveDir.z * speed);
        rb.linearVelocity = velocidadFinal;

        
        if (anim != null)
        {
           
            anim.SetFloat("Speed", moveDir.magnitude);
            anim.SetBool("Suelo", suelo); // Sincronizamos el parámetro del suelo[cite: 2]
        }

       
        if (Input.GetButtonDown("Jump") && suelo)
        {
            
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            suelo = false;

            if (anim != null)
            {
                anim.SetBool("Suelo", false);
                anim.SetTrigger("Jump");
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            suelo = true;
            if (anim != null) anim.SetBool("Suelo", true);
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            suelo = true;
        }
    }
    
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            suelo = false;
            if (anim != null) anim.SetBool("Suelo", false);
        }
    }
}