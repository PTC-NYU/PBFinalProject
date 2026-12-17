using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;


public class AudioManager : MonoBehaviour
{
    public DialogueRunner DialogueRunner;
    public GameObject lineAdvancer;
    
    public AudioSource clickAudioSource;
    public AudioSource sfxAudioSource;
    
    public AudioClip clickSound;
    public AudioClip[] sounds;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && DialogueRunner.IsDialogueRunning &&
            lineAdvancer.activeInHierarchy)
        {
            PlayClick();
        }
    }

    public void PlayClick()
    {
        clickAudioSource.PlayOneShot(clickSound);
    }

    [YarnCommand("sfx")]
    public void PlaySfx(string soundName)
    {
        foreach (AudioClip sound in sounds)
        {
            if (sound != null && sound.name == soundName)
            {
                sfxAudioSource.PlayOneShot(sound);
                return;
            }
        }
        
        Debug.Log(soundName + " Is not on the sound list!");
    }
}
