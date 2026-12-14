using UnityEngine;
using UnityEngine.EventSystems;

public class LevelSelectNavigation : MonoBehaviour
{
    [SerializeField] private Camera mainCam;
    [SerializeField] private Transform starterPos;
    [SerializeField] private float camLerpSpeed;
    [SerializeField] private float camZoomInAmount = 200;

    private Transform currentSelected;
    private Transform lastSelected;
    private float camDefaultZoomAmount;
    private float lerpTime = 0;
    private float zoomLerpTime = 0;
    
    public static bool inOrbit = false;

    private void MoveCamToSelected()
    {
        mainCam.transform.position = Vector2.Lerp(lastSelected.position,
            currentSelected.position,
            lerpTime);

        lerpTime = Time.deltaTime * camLerpSpeed;

        if (mainCam.transform.position == currentSelected.position)
        {
            return;
        }
    }

    private void ReturnCamToStart()
    {
        mainCam.transform.position = Vector2.Lerp(lastSelected.position,
            starterPos.position,
            lerpTime);

        lerpTime = Time.deltaTime * camLerpSpeed;

        if (mainCam.transform.position == starterPos.position)
        {
            return;
        }
    }

    private void CamZoomIn()
    {
        mainCam.orthographicSize = Mathf.Lerp(camDefaultZoomAmount, camZoomInAmount, zoomLerpTime);

        if (zoomLerpTime < 1)
        {
            zoomLerpTime += Time.deltaTime * camLerpSpeed;
        }
    }

    private void CamZoomOut()
    {
        mainCam.orthographicSize = Mathf.Lerp(camDefaultZoomAmount, camZoomInAmount, zoomLerpTime);

        if (zoomLerpTime > 0)
        {
            zoomLerpTime -= Time.deltaTime * camLerpSpeed;
        }
    }

    private void Start()
    {
        lastSelected = starterPos;
        currentSelected = starterPos;
        camDefaultZoomAmount = mainCam.orthographicSize;
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            if (!EventSystem.current.currentSelectedGameObject.CompareTag("PlanetButton"))
            {
                return;
            }

            currentSelected = EventSystem.current.currentSelectedGameObject.transform;
            lastSelected = mainCam.transform;

            CamZoomIn();
            MoveCamToSelected();
        }
        else if (EventSystem.current.currentSelectedGameObject == null && !inOrbit)
        {
            CamZoomOut();
            ReturnCamToStart();
        }
    }
}
