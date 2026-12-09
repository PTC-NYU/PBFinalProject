using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class floorManager : MonoBehaviour
{
    string nextScene;
    public string currentScene;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentScene = SceneManager.GetActiveScene().name;
    }

    public void LoadSceneUpstairs()
    {
            SceneManager.LoadScene("Upstairs");
    }
    public void LoadSceneDownstairs()
    {
        SceneManager.LoadScene("FirstFloor");
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
