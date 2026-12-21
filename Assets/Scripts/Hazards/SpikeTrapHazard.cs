using UnityEngine;

public class SpikeTrapHazard : MonoBehaviour
{
    [SerializeField] Transform[] spikePositions;
    [SerializeField] GameObject spikes;
    [SerializeField] float stabSpeed;
    [SerializeField] float retractSpeed;
    [SerializeField] ReusableHazardTrigger trigger;

    private bool canStab = false;
    private float lerpSpeed = 0;

    private void Awake()
    {
        trigger.OnTriggerTriggered += AllowedToStab;
    }

    void AllowedToStab()
    {
        canStab = true;
    }

    void SpikeStab()
    {
        spikes.transform.position = Vector3.Lerp(spikePositions[0].position, spikePositions[1].position, lerpSpeed);

        if (spikes.transform.position == spikePositions[1].position)
        {
            canStab = false;
        }
    }

    void SpikeReset()
    {
        spikes.transform.position = Vector3.Lerp(spikePositions[0].position, spikePositions[1].position, lerpSpeed);
    }

    private void Update()
    {
        if (canStab)
        {
            SpikeStab();
        }
        else if (!canStab)
        {
            SpikeReset();
        }

        if (lerpSpeed < 1 && canStab)
        {
            lerpSpeed += Time.deltaTime * stabSpeed;
        }
        else if (lerpSpeed > 0 && !canStab)
        {
            lerpSpeed -= Time.deltaTime * retractSpeed;
        }
    }

    private void OnDestroy()
    {
        trigger.OnTriggerTriggered -= AllowedToStab;
    }
}
