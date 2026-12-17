using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    Rigidbody2D rb;

    Vector2 moveInput;
    
    private Animator animator;

    public bool hasCamera = false;
    bool canPickUp = false;
    bool isTalking = false;
    GameObject camera;
    
    public floorManager floorManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        floorManager = GetComponent<floorManager>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed;

        if (Keyboard.current.xKey.wasPressedThisFrame && canPickUp && !hasCamera)
        {
            string itemName = camera.name;
            string nextScene = " ";

            if (itemName == "Camera")
            {
                nextScene = "CameraEnd";
            }
            else if (itemName == "Phone")
            {
                nextScene = "PhoneEnd";
            }

            if (nextScene != " ")
            {
                hasCamera = true;
                Destroy(camera);
                SceneManager.LoadScene(nextScene);
            }
            
        }

        if (Keyboard.current.xKey.wasPressedThisFrame && isTalking)
        {
            Debug.Log("VN SCENE");
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking", true);

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
        
        moveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pickup"))
        {
            canPickUp = true;
            camera = other.gameObject;
        }
        
        if (other.CompareTag("Character"))
        {
            Debug.Log(other.name);
            isTalking = true;
        }

        if (other.CompareTag("Stairs"))
        {
            if (floorManager.currentScene == "FirstFloor" || floorManager.currentScene == "FirstFloor2")
            {
                floorManager.LoadSceneUpstairs();
            }
            if (floorManager.currentScene == "Upstairs")
            {
                floorManager.LoadSceneDownstairs();
            }
        }

        if (other.CompareTag("Transport"))
        {
            floorManager.LoadScene(other.gameObject.name);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Pickup"))
        {
            canPickUp = false;
            camera = null;
        }
    }
}
