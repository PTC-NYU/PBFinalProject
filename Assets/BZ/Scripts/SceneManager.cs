using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class floorManager : MonoBehaviour
{
    //string nextScene;
    public string currentScene;
    public SceneTransition transition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentScene = SceneManager.GetActiveScene().name;
    }

    public void LoadSceneUpstairs()
    {
            transition.ChangeScene("Upstairs");
    }
    public void LoadSceneDownstairs()
    {
        transition.ChangeScene("FirstFloor");
    }
}
