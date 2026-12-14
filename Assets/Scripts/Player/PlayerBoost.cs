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
    [SerializeField] public int overheatMult;
    [SerializeField] private int coolingMult;
    [SerializeField] private GameObject overheatCooldown;
    [SerializeField] private float overheatCooldownTime;

    public bool allowedToRotate = true;
    private bool canCoolDown = false;
    private float maxOverheat = 100;
    public float currentOverheat;

    private HealthComponent healthComponent;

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
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            Vector2 lookDirection = mousePosition - thrusterRb.transform.position;

            float lookAngle = Vector2.SignedAngle(-Vector2.up, lookDirection);

            thrusterRb.transform.eulerAngles = new Vector3(0, 0, lookAngle);
        }
        else
        {
            return;
        }
    }

    private void CoolDown()
    {
        canCoolDown = true;
    }

    void Start()
    {
        playerFlyingActions = playerActions.FindActionMap("JetPack");
        healthComponent = player.GetComponent<HealthComponent>();
        currentOverheat = 0;
    }

    void Update()
    {
        if (player.GetComponent<PlayerMovement>().currentMovementState == MOVEMENT_STATE.FLYING && healthComponent.isAlive)
        {
            playerFlyingActions.Enable();

            MouseRotate();

            if (playerFlyingActions.FindAction("Boost").IsPressed() && currentOverheat <= maxOverheat)
            {
                playerRb.AddForce(thrusterRb.transform.up * boostForce * Time.deltaTime);

                currentOverheat += Time.deltaTime * overheatMult;
                overheatCooldown.GetComponent<Timer>().StartTimer();
            }
            else if (overheatCooldown.GetComponent<Timer>().isFinished && currentOverheat >= 0)
            {
                currentOverheat -= Time.deltaTime * coolingMult;
            }
        }
        else
        {
            playerFlyingActions.Disable();
            currentOverheat = 0;
        }
    }
}
