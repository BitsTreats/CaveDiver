using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static PlayerMovement;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputActionAsset playerActions;
    [SerializeField] Rigidbody2D playerRb;
    [SerializeField] GroundCheck groundCheck;
    private InputActionMap playerGroundedActions;

    [SerializeField] private float movementSpeed;
    [SerializeField] private float maxMovementSpeed = 12f;
    [SerializeField] private float jumpForce;

    private float movementDir;

    public delegate void PlayerInteraction();
    public static event PlayerInteraction OnPlayerInteraction;

    public MOVEMENT_STATE currentMovementState = MOVEMENT_STATE.GROUNDED;

    private HealthComponent healthComponent;

    public enum MOVEMENT_STATE
    {
        GROUNDED,
        FLYING
    }

    private void Awake()
    {
        playerActions.FindAction("Movement").performed += context => HandleMovement(context.ReadValue<Vector2>());
        playerActions.FindAction("Jump").performed += context => HandleJump();
        playerActions.FindAction("PickUp").performed += context => Interaction();
    }

    void Start()
    {
        playerGroundedActions = playerActions.FindActionMap("Grounded");
        healthComponent = gameObject.GetComponent<HealthComponent>();
        playerRb = GetComponent<Rigidbody2D>();
        playerGroundedActions.Enable();
    }

    void MovementSpeedLimiter()
    {
        if (playerRb.linearVelocity.magnitude > maxMovementSpeed)
        {
            playerRb.linearVelocity = Vector2.ClampMagnitude(playerRb.linearVelocity, maxMovementSpeed);
        }
    }

    void HandleMovement(Vector2 dir)
    {
        movementDir = dir.x;
    }

    void HandleJump()
    {
        if (currentMovementState == MOVEMENT_STATE.GROUNDED && playerRb != null)
        {
            playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            movementDir = 0;
        }
        else
        {
            return;
        }
    }
    
    void Interaction()
    {
        if (OnPlayerInteraction != null && healthComponent.isAlive)
        {
            OnPlayerInteraction();
        }
    }

    void FixedUpdate()
    {
        if (currentMovementState == MOVEMENT_STATE.GROUNDED && healthComponent.isAlive)
        {
            playerRb.AddForceX(movementDir * movementSpeed, ForceMode2D.Force);
            MovementSpeedLimiter();
        }
    }

    private void OnDestroy()
    {
        playerActions.FindAction("Movement").performed -= context => HandleMovement(context.ReadValue<Vector2>());
        playerActions.FindAction("Jump").performed -= context => HandleJump();
        playerActions.FindAction("PickUp").performed -= context => Interaction();
    }
}
