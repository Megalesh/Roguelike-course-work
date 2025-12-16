using Ares;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private Actor actor;

    [SerializeField] private float movingSpeed = 5f;

    private float minMovingSpeed = 0.1f;
    private bool isRunning = false;
    private bool isRunningRight;
    private bool movementLocked = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        actor = GetComponent<Actor>();
    }

    private void FixedUpdate()
    {
        if (!movementLocked)
        {
            HandleMovement();
        }
    }

    private void HandleMovement()
    {
        Vector2 inputVector = GameInput.instance.GetMovementVector();
        inputVector = inputVector.normalized;
        rb.MovePosition(rb.position + inputVector * (Time.fixedDeltaTime * movingSpeed));

        if (Mathf.Abs(inputVector.x) > minMovingSpeed || Mathf.Abs(inputVector.y) > minMovingSpeed)
        {
            isRunning = true;
            if (inputVector.x > 0) isRunningRight = true;
            else isRunningRight = false;
        }
        else
        {
            isRunning = false;
        }
    }

    public bool IsRunning()
    {
        return isRunning;
    }

    public bool IsRunningRight() 
    {  
        return isRunningRight; 
    }

    public void LockMovement()
    {
        movementLocked = true;
        isRunning = false;
        rb.velocity = Vector2.zero;
    }

    public void UnlockMovement()
    {
        movementLocked = false;
    }

    public void OnMouseDown()
    {
        PartyManager.Instance.SetActiveCharacter(actor);
    }
}