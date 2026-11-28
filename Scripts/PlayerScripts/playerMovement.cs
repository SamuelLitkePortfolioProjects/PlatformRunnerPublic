
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    
    public float moveSpeed = 3f;
    public float jumpForce = 6f;
    public float runSpeed = 5.5f;
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    private float speed;
    private Rigidbody rb;
    private bool isGrounded;

   

    
    //this is used for the TAB rotation
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        speed = moveSpeed;
    }
    
    float forward_back;
    float left_right;
    void Update()
    {
        forward_back = Input.GetAxis("Vertical");
        left_right = Input.GetAxis("Horizontal");  

        if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            speed = runSpeed;
        }
        else
        {
            speed = moveSpeed;
        }
        
        transform.Translate(Vector3.forward * left_right * speed * Time.deltaTime);
        transform.Translate(Vector3.left * forward_back * speed * Time.deltaTime);

        



        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
       
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); // reset vertical velocity
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
    }
   
}
