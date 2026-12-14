using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLauncher : MonoBehaviour
{
    public void RestartCurrentLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LaunchLevelByName(string levelName)
    {
        Scene sceneToLoad = SceneManager.GetSceneByName(levelName);
        if (sceneToLoad != null)
        {
            SceneManager.LoadScene(levelName);
        }
        else
        {
            return;
        }
    }
}
