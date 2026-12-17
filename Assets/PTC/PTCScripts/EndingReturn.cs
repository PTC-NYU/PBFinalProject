using UnityEngine;
using Yarn.Unity;
using UnityEngine.InputSystem;

public class EndingReturn : MonoBehaviour
{
    public SceneTransition sceneTransition;

    bool canReturn = false;
    // Update is called once per frame
    void Update()
    {
        if (canReturn && Keyboard.current.yKey.wasPressedThisFrame)
        {
            canReturn = false;
            sceneTransition.ChangeScene("Upstairs2");
        }
    }
    
    [YarnCommand("EnableReturn")]
    public void EnableReturn()
    {
        canReturn = true;
    }

}
