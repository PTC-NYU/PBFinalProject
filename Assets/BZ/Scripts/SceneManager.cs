using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    string nextScene;
    bool changingScene = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        SceneManager.LoadScene(nextScene);
    }
}
