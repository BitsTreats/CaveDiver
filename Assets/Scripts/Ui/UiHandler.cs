using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UiHandler : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject thruster;
    [SerializeField] private Timer stopWatch;
    [SerializeField] private UIDocument shipIntegrityBar;
    [SerializeField] private UIDocument shipUi;
    [SerializeField] private Canvas gameOverScreen;
    [SerializeField] private Canvas victoryScreen;
    [SerializeField] private Canvas pauseScreen;

    private VisualElement heatlhBarMask;
    private InputActionAsset uiInputModule;
    private HealthComponent playerHealthComponent;

    private void Awake()
    {
        playerHealthComponent = player.GetComponent<HealthComponent>();
        playerHealthComponent.OnDeath += HandleGameOverScreen;
        LevelFinish.OnLevelComplete += HandleVictoryScreen;
    }

    private void Start()
    {
        heatlhBarMask = shipIntegrityBar.rootVisualElement.Q<VisualElement>("HealthBarMask");
        gameOverScreen.gameObject.SetActive(false);
        uiInputModule = EventSystem.current.GetComponent<InputSystemUIInputModule>().actionsAsset;
    }

    private void HandlePause()
    {
        Time.timeScale = 0f;
        player.GetComponent<PlayerBoost>().allowedToRotate = false;
    }

    private void HandleContinue()
    {
        Time.timeScale = 1.0f;
        player.GetComponent<PlayerBoost>().allowedToRotate = true;
    }

    private void HandleOnScreenUi()
    {
        shipUi.rootVisualElement.Q<Label>("OverheatText").text = $"Overheat amount: {player.GetComponent<PlayerBoost>().currentOverheat:0}";
        shipUi.rootVisualElement.Q<Label>("TimerText").text = $"Current time: {stopWatch.timeLeft:f}s";
        float healthRatio = player.GetComponent<HealthComponent>().currentHealth / player.GetComponent<HealthComponent>().GetMaxHealth();
        float healthPercent = Mathf.Lerp(0, 100, healthRatio);
        heatlhBarMask.style.width = Length.Percent(healthPercent);
    }

    private void HandlePauseScreen()
    {
        if (uiInputModule.FindAction("Cancel").WasReleasedThisFrame() && pauseScreen.gameObject.activeInHierarchy)
        {
            pauseScreen.gameObject.SetActive(false);
            HandleContinue();
        }
        else if (uiInputModule.FindAction("Cancel").WasReleasedThisFrame() && !pauseScreen.gameObject.activeInHierarchy)
        {
            pauseScreen.gameObject.SetActive(true);
            HandlePause();
        }
    }

    private void HandleGameOverScreen()
    {
        gameOverScreen.gameObject.SetActive(true);
        HandlePause();
    }

    private void HandleVictoryScreen()
    {
        victoryScreen.gameObject.SetActive(true);
        GameObject.FindGameObjectWithTag("VictoryTime").GetComponent<TextMeshProUGUI>().text = $"Your time: {stopWatch.timeLeft:f}s";
        HandlePause();
    }

    public void ContinueGameHelper()
    {
        pauseScreen.gameObject.SetActive(false);
        HandleContinue();
    }

    void Update()
    {
        if (!GameManager.isLevelFinished)
        {
            HandleOnScreenUi();
            HandlePauseScreen();
        }
    }

    private void OnDestroy()
    {
        playerHealthComponent.OnDeath -= HandleGameOverScreen;
        LevelFinish.OnLevelComplete -= HandleVictoryScreen;
    }
}
