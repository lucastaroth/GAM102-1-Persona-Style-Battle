using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Procedural_Texture_1 : MonoBehaviour
{
    [SerializeField] private Color textureColour;
    private Texture2D screenTexture;





  
    void Start()
    {
        screenTexture = new Texture2D(32, 32);
        screenTexture.wrapMode = TextureWrapMode.Repeat;
    }

    




    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var newTexture = CreateNewPixelArray(screenTexture, textureColour);
            screenTexture.SetPixels(newTexture);
            screenTexture.Apply();
        }
    }

    private Color[] CreateNewPixelArray(Texture2D textureToWriteTo, Color colourToWrite)
    {
        Color[] pixels = textureToWriteTo.GetPixels();

        for(int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = colourToWrite;
        }

        return pixels;
    }

    private void OnGUI()
    {
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), screenTexture);
    }
}
