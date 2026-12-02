using UnityEngine;
using Yarn;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using UnityEngine;

public class SceneTransition : MonoBehaviour
{
    
    [Header("Fade Settings")]
    public CanvasGroup fade;
    public float duration = 1f;
    
    bool fadingIn = false;
    bool fadingOut = false;

    string nextScene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        fade.alpha = 1f;
        fade.blocksRaycasts = true;

        fadingIn = true;
    }

    // Update is called once per frame
    void Update()
    {
        float fadeSpeed = Time.deltaTime / Mathf.Max(0.01f, duration);


        if (fadingIn)
        {
            fade.alpha -= Mathf.MoveTowards(fade.alpha, 0f, fadeSpeed);

            if (fade.alpha <= 0f)
            {
                fadingIn = false;
                fade.blocksRaycasts = false;
            }
        }
        else if (fadingOut)
        {
            fade.alpha += Mathf.MoveTowards(fade.alpha, 1f, fadeSpeed);
        }

        if (fade.alpha >= 1f)
        {
            fadingOut = false;
            
            SceneManager.LoadScene(nextScene);

        }
    }

    [YarnCommand("scene")]
    public void ChangeScene(string sceneName)
    {
        if (fadingOut)
        {
            return;
        }

        nextScene = sceneName;

        fadingIn = false;
        fadingOut = true;
        
        fade.blocksRaycasts = true; 
    }
}
