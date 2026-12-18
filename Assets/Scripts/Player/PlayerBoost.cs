using UnityEngine;
using UnityEngine.InputSystem;
using static PlayerMovement;

public class PlayerBoost : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private Rigidbody2D thrusterRb;
    [SerializeField] InputActionAsset playerActions;
    [SerializeField] private float boostForce;
    [SerializeField] private float maxBoostSpeed = 50;
    [SerializeField] public int overheatMult;
    [SerializeField] private int coolingMult;
    [SerializeField] private GameObject overheatCooldown;
    [SerializeField] private float overheatCooldownTime;

    public bool allowedToRotate = true;
    private float maxOverheat = 100;
    public float currentOverheat;
    private Vector3 mousePosition;

    private bool boosting;

    private HealthComponent healthComponent;

    private void Awake()
    {
        playerActions.FindAction("Boost").performed += context => HandleBoost(context.ReadValue<float>());
        playerActions.FindAction("Boost").canceled += context => HandleBoost(context.ReadValue<float>());
    }

    public void ReduceOverheat(float reduceAmount)
    {
        if (currentOverheat - reduceAmount > 0)
        {
            currentOverheat -= reduceAmount;
        }
        else
        {
            currentOverheat = 0;
        }
    }

    private InputActionMap playerFlyingActions;

    void MouseRotate()
    {
        if (allowedToRotate)
        {
            mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            Vector2 lookDirection = mousePosition - thrusterRb.transform.position;

            float lookAngle = Vector2.SignedAngle(-Vector2.up, lookDirection);

            thrusterRb.transform.eulerAngles = new Vector3(0, 0, lookAngle);
        }
        else
        {
            return;
        }
    }

    private void HandleBoost(float contextVal)
    {
        Debug.Log(contextVal);
        if (contextVal > 0)
        {
            boosting = true;
        }
        else
        {
            boosting = false;
        }
    }

    private void Boost()
    {
        if (boosting && currentOverheat <= maxOverheat)
        {
            playerRb.AddForce(thrusterRb.transform.up * boostForce, ForceMode2D.Force);

            currentOverheat += Time.deltaTime * overheatMult;

            overheatCooldown.GetComponent<Timer>().StartTimer();
        }
    }

    void BoostSpeedLimiter()
    {
        if (playerRb.linearVelocity.magnitude > maxBoostSpeed)
        {
            playerRb.linearVelocity = Vector2.ClampMagnitude(playerRb.linearVelocity, maxBoostSpeed);
        }
    }

    private void HandleCoolDown()
    {
        if (overheatCooldown.GetComponent<Timer>().isFinished && currentOverheat >= 0)
        {
            currentOverheat -= Time.deltaTime * coolingMult;
        }
    }

    void Start()
    {
        playerFlyingActions = playerActions.FindActionMap("JetPack");
        healthComponent = player.GetComponent<HealthComponent>();
        currentOverheat = 0;
    }

    void FixedUpdate()
    {
        if (player.GetComponent<PlayerMovement>().currentMovementState == MOVEMENT_STATE.FLYING && healthComponent.isAlive)
        {
            playerFlyingActions.Enable();

            MouseRotate();

            BoostSpeedLimiter();

            Boost();

            HandleCoolDown();
        }
        else
        {
            playerFlyingActions.Disable();
            currentOverheat = 0;
        }
    }

    private void OnDestroy()
    {
        playerActions.FindAction("Boost").performed -= context => HandleBoost(context.ReadValue<float>());
        playerActions.FindAction("Boost").canceled -= context => HandleBoost(context.ReadValue<float>());
    }
}
