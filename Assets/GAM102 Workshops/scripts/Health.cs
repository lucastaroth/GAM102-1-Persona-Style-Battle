using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    public float playerHealth = 100;

    public Image healthBar;

    public TMP_Text displayText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.fillAmount = playerHealth / 100;

        displayText.text = $"Health = {playerHealth}";
    }
}
