using System;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

[RequireComponent(typeof(MeshRenderer))]
public class Procedural_Texture_2 : MonoBehaviour
{

    [SerializeField] private Color[] colours;
    private MeshRenderer _mesh;
    private Material _material;
    private Texture2D _currentTexture;

    private int _currentColour = 0;

    private const string BASEMAP = "_BaseMap";
    private const int TEXTURESIZE = 128;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (_mesh == null)
        {
            _mesh = GetComponent<MeshRenderer>();

            Assert.IsNotNull( _mesh );
        }

        _material = _mesh.material;

        _currentTexture = new Texture2D(TEXTURESIZE, TEXTURESIZE);
        _currentTexture.wrapMode = TextureWrapMode.Clamp;
        _currentTexture.filterMode = FilterMode.Bilinear;

        _material.SetTexture(BASEMAP, _currentTexture);

        ChangeColour();
    }

    private void ChangeColour()
    {
        _currentColour++;

        for (int y = 0; y < _currentTexture.height; y++)
        {
            for (int x = 0; x < _currentTexture.width; x++)
            {
                _currentTexture.SetPixel(x, y, colours[_currentColour%colours.Length]);
            }
        }

        _currentTexture.Apply();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            ChangeColour();
        }
    }
}
