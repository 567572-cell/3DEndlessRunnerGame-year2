using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float movementSpeed = 1f;
    public float jumpHeight;
    public float rotationSpeed;
    private float movementX;
    private float movementY;
    public Animator anim;   
    public string jumpTrigger = "Jump";
    public string slideTrigger = "Roll";
    public string dieTrigger = "Die";
    public string groundedBool = "Grounded";
    Rigidbody rb;
    int pos = 1;            


    public Transform leftPos;
    public Transform rightPos;
    public Transform middlePos;

    InputAction moveAction;
    InputAction jumpAction;
    
    public GameObject groundPrefab;

   
    public Animator turnAnim;          
    public float slideTime = 0.8f;    
    public GameManager gameManager;  
    CapsuleCollider capsule;
    bool isSliding = false;
    bool isDead = false;

    public float swipeDistance = 80f; 
    Vector2 touchStart;
    bool swipeUsed = true;
    bool swipeLeft, swipeRight, swipeUp, swipeDown;

    public AudioSource runSound;
    public AudioSource pickupSound;
    public AudioSource hitSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();   

   
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");


    }

    private void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

   

    private void Update()
    {
        if (isDead) return;   

        ReadSwipe();  
        Move();
       
        jump();
       

        slide();   

        if (anim != null) anim.SetBool(groundedBool, IsGrounded());   

        if (transform.position.y < -5f) Die();  
    }

    private void Move()
    {
        float xInput = moveAction.ReadValue<Vector2>().x;


        if ((Keyboard.current != null && Keyboard.current.aKey.wasPressedThisFrame) || swipeLeft)  
        {

            if (pos < 2)
            {
                pos++;
                if (turnAnim != null) turnAnim.SetTrigger("TurnLeft");   

            }
        }
        if ((Keyboard.current != null && Keyboard.current.dKey.wasPressedThisFrame) || swipeRight)   
        {
            if ( pos > 0)
            {
                pos--;
                if (turnAnim != null) turnAnim.SetTrigger("TurnRight");  
            }
                
        }
        
        rb.transform.position = new Vector3(leftPos.position.x, transform.position.y, transform.position.z);
        if (pos == 0)
        {
            rb.transform.position = new Vector3(rightPos.position.x, transform.position.y, transform.position.z);
        }
        if (pos == 1)
        {
            rb.transform.position = new Vector3(middlePos.position.x, transform.position.y, transform.position.z);
        }
        if (pos == 2)                            
        {
            rb.transform.position = new Vector3(leftPos.position.x, transform.position.y, transform.position.z);
        }
        

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, movementSpeed);   

      
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Spawn"))
        {
            Instantiate(groundPrefab, new Vector3(62.8f, 0, 67.4f), Quaternion.identity);

        }
        
        if (other.gameObject.CompareTag("Banana"))
        {
            gameManager.AddBanana();
            if (pickupSound != null) pickupSound.Play();
            Destroy(other.gameObject);
        }
    }

    void jump()
    {
        
        if ((jumpAction.WasPressedThisFrame() || swipeUp) && IsGrounded())   
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpHeight, rb.linearVelocity.z);   
            if (anim != null) anim.SetTrigger(jumpTrigger);   
        }


        

        
        
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.5f);
    }

    
    void slide()
    {
        bool slidePressed = (Keyboard.current != null && Keyboard.current.sKey.wasPressedThisFrame) || swipeDown;  
        if (slidePressed && isSliding == false)
        {
            isSliding = true;
            capsule.height = 1f;
            capsule.center = new Vector3(0f, -0.5f, 0f);
            if (anim != null) anim.SetTrigger(slideTrigger);
            Invoke("StopSlide", slideTime);
        }
    }

    void StopSlide()
    {
        isSliding = false;
        capsule.height = 2f;
        capsule.center = Vector3.zero;
    }

  
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;  
        if (anim != null) anim.SetTrigger(dieTrigger);
        if (runSound != null) runSound.Stop();
        if (hitSound != null) hitSound.Play();
        gameManager.GameOver();
    }

   
    void ReadSwipe()
    {
        swipeLeft = false;
        swipeRight = false;
        swipeUp = false;
        swipeDown = false;

        if (Touchscreen.current == null) return;   

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            touchStart = touch.position.ReadValue();
            swipeUsed = false;
        }

        if (touch.press.isPressed && swipeUsed == false)
        {
            Vector2 swipe = touch.position.ReadValue() - touchStart;

            if (swipe.magnitude > swipeDistance)
            {
                swipeUsed = true;   

                if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                {
                    if (swipe.x < 0) swipeLeft = true;
                    else swipeRight = true;
                }
                else
                {
                    if (swipe.y > 0) swipeUp = true;
                    else swipeDown = true;
                }
            }
        }
    }

    
    public void LeftArrow()
    {
        if (isDead) return;
        if (pos < 2)
        {
            pos++;
            if (turnAnim != null) turnAnim.SetTrigger("TurnLeft");
        }
    }

    public void RightArrow()
    {
        if (isDead) return;
        if (pos > 0)
        {
            pos--;
            if (turnAnim != null) turnAnim.SetTrigger("TurnRight");
        }
    }
}
