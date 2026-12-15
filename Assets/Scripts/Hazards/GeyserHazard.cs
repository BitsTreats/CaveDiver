using UnityEngine;

public class GeyserHazard : MonoBehaviour
{
    [SerializeField] private GameObject water;
    [SerializeField] private GameObject[] waterPositions;
    [SerializeField] private Timer geyserStateChangeTimer;
    [SerializeField] private float geyserWaterSpeed;

    private bool isMaxHeight = false;
    private bool isTimerStarted = false;

    float lerpTime = 0;

    private void MoveWater()
    {
        water.transform.position = Vector3.Lerp(waterPositions[0].transform.position, waterPositions[1].transform.position, lerpTime);

        if (water.transform.position == waterPositions[0].transform.position && isMaxHeight)
        {
            isMaxHeight = false;
            geyserStateChangeTimer.durationInSeconds = Random.Range(1.5f, 5);
            geyserStateChangeTimer.StartTimer();
        }
        else if(water.transform.position == waterPositions[1].transform.position && !isMaxHeight)
        {
            isMaxHeight = true;
            geyserStateChangeTimer.durationInSeconds = Random.Range(1.5f, 5);
            geyserStateChangeTimer.StartTimer();
        }

        if (isMaxHeight && geyserStateChangeTimer.isFinished)
        {
            lerpTime -= Time.deltaTime * geyserWaterSpeed;
        }
        else if (!isMaxHeight && geyserStateChangeTimer.isFinished)
        {
            lerpTime += Time.deltaTime * geyserWaterSpeed;
        }
    }

    private void Start()
    {
        water.transform.position = waterPositions[0].transform.position;
        geyserStateChangeTimer.StartTimer();
    }

    private void Update()
    {
        MoveWater();
    }
}
