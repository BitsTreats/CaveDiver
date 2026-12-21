using UnityEngine;

public class SpikeTrapHazard : MonoBehaviour
{
    [SerializeField] Transform[] spikePositions;
    [SerializeField] GameObject spikes;
    [SerializeField] float spikeSpeed;
    [SerializeField] ReusableHazardTrigger trigger;

    private bool isAtTop = false;
    private bool canStab = false;
    private float lerpSpeed = 0;

    private void OnEnable()
    {
        trigger.OnTriggerTriggered += AllowedToStab;
    }

    void AllowedToStab()
    {
        canStab = true;
    }

    void SpikeStab()
    {
        spikes.transform.position = Vector3.Lerp(spikes.transform.position, spikePositions[1].position, lerpSpeed);

        if (spikes.transform.position == spikePositions[1].position && !isAtTop)
        {
            lerpSpeed = 0;
            isAtTop = true;
            canStab = false;
        }
    }

    void SpikeReset()
    {
        spikes.transform.position = Vector3.Lerp(spikes.transform.position, spikePositions[0].position, lerpSpeed);

        if (spikes.transform.position == spikePositions[0].position && isAtTop)
        {
            lerpSpeed = 0;
            isAtTop = false;
        }
    }

    private void Update()
    {
        if (!isAtTop && canStab)
        {
            SpikeStab();
        }
        else if (isAtTop && !canStab)
        {
            SpikeReset();
        }
        else
        {
            return;
        }

        if (canStab)
        {
            lerpSpeed += spikeSpeed * Time.deltaTime;
        }
        else
        {
            lerpSpeed -= spikeSpeed * Time.deltaTime;
        }
    }

    private void OnDisable()
    {
        trigger.OnTriggerTriggered -= AllowedToStab;
    }
}
