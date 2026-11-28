using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void NextScene() 
    {
        int sceneCount = SceneManager.sceneCountInBuildSettings - 1;
        int scene = SceneManager.GetActiveScene().buildIndex + 1;
        if (scene > sceneCount) scene = 0;
        SceneManager.LoadScene(scene);
    }
}
