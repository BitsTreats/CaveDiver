using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timeLeft { get; private set; }
    public bool isStopped { get; private set; }
    public bool isFinished { get; private set; }
    public bool isStarted { get; private set; }

    [SerializeField] public float durationInSeconds;
    [SerializeField] private TIMER_TYPE timerType;
    [SerializeField] private TimerTrigger trigger;

    public delegate void TimerTimeOut();
    public event TimerTimeOut OnTimerTimeOut;

    private float originalMaxTime;

    private GameObject player;
    private HealthComponent playerHealthComponent;

    private enum TIMER_TYPE
    {
        REGULAR,
        REPEAT,
        STOPWATCH
    }

    private void Awake()
    {
        LevelFinish.OnLevelComplete += StopTimer;

        if (timerType == TIMER_TYPE.STOPWATCH)
        {
            trigger.OnTimerTriggered += StartTimer;
        }
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerHealthComponent = player.GetComponent<HealthComponent>();
        playerHealthComponent.OnDeath += StopTimer;
        isStopped = true;
    }

    public void StartTimer()
    {
        originalMaxTime = durationInSeconds;
        timeLeft = durationInSeconds;
        isStopped = false;
        isFinished = false;
        isStarted = true;
    }

    public void StopTimer()
    {
        isStopped = true;
    }

    private void RegularTimerLoop()
    {
        if (!isStopped && timeLeft >= 0)
        {
            timeLeft -= Time.deltaTime;
        }
        else if (!isStopped && timeLeft <= 0)
        {
            isFinished = true;
            isStarted = false;
            if (OnTimerTimeOut != null)
            {
                OnTimerTimeOut.Invoke();
            }
            StopTimer();
        }
    }

    private void RepeatTimerLoop()
    {
        if (!isStopped && timeLeft >= 0)
        {
            timeLeft -= Time.deltaTime;
        }
        else if (!isStopped && timeLeft <= 0)
        {
            isFinished = true;
            isStarted = false;
            if (OnTimerTimeOut != null)
            {
                OnTimerTimeOut.Invoke();
                Debug.Log("Time out invoked!");
            }
            StartTimer();
        }
    }

    private void StopWatchLoop()
    {
        if (!isStopped) timeLeft += Time.deltaTime;
    }

    private void Update()
    {
        switch (timerType)
        {
            case TIMER_TYPE.REGULAR:
                RegularTimerLoop();
                break;
            case TIMER_TYPE.REPEAT:
                RepeatTimerLoop();
                break;
            case TIMER_TYPE.STOPWATCH:
                StopWatchLoop();
                break;
            default:
                RegularTimerLoop();
                break;
        }
    }

    private void OnDestroy()
    {
        LevelFinish.OnLevelComplete -= StopTimer;
        playerHealthComponent.OnDeath -= StopTimer;

        if (timerType == TIMER_TYPE.STOPWATCH)
        {
            trigger.OnTimerTriggered -= StartTimer;
        }
    }
}
