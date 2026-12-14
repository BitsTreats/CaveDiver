using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelShower : MonoBehaviour
{
    [SerializeField] private EventSystem _eventSystem;

    private string planetName;
    private TextMeshProUGUI buttonText;
    private GameObject levelsHolder;
    private GameObject parentPlanet;
    
    private GameObject[] otherPlanets;

    public void StoreCurrentPlanetInfo()
    {
        if (_eventSystem.currentSelectedGameObject != null)
        {
            buttonText = _eventSystem.currentSelectedGameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            if (buttonText.text.ToLower().Contains("planet")) planetName = buttonText.text;
            levelsHolder = _eventSystem.currentSelectedGameObject.transform.GetChild(1).gameObject;
            parentPlanet = _eventSystem.currentSelectedGameObject.transform.parent.gameObject;
        }
        else
        {
            return;
        }
    }

    public void ShowOrHideLevels()
    {
        if (LevelSelectNavigation.inOrbit)
        {
            levelsHolder.gameObject.SetActive(false);
            LevelSelectNavigation.inOrbit = false;
            buttonText.text = planetName;
            HideOtherPlanets(otherPlanets);
        }
        else
        {
            LevelSelectNavigation.inOrbit = true;
            levelsHolder.gameObject.SetActive(true);
            buttonText.text = "Leave Orbit";
            HideOtherPlanets(otherPlanets);
        }   
    }

    private void HideOtherPlanets(GameObject[] planets)
    {
        if (LevelSelectNavigation.inOrbit)
        {
            foreach (GameObject planet in planets)
            {
                if (planet == parentPlanet)
                {
                    continue;
                }

                planet.SetActive(false);
            }
        }
        else
        {
            foreach (GameObject planet in planets)
            {
                if (planet == parentPlanet)
                {
                    continue;
                }

                planet.SetActive(true);
            }
        }
    }

    private void Start()
    {
        otherPlanets = GameObject.FindGameObjectsWithTag("Planet");
    }
}
