using UnityEngine;
using UnityEngine.InputSystem;

public class AudioExample : MonoBehaviour
{
    public AudioSource audioSource;
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            Debug.Log("Playing sound!");
            //Play sound here...
            audioSource.Play();
        }
    }
}
