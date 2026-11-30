using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

public class UiController : MonoBehaviour
{
    [Header("Script References")]
    private SkillMenuInitialisor skillMenuInitialisor;


    [Header("UI Elements")]
    public GameObject skillButton;
    public GameObject attackButton;
    public GameObject guardButton;
    public GameObject skillMenu;
    public GameObject statusBars;
    public GameObject targetButtons;

    public GameObject endScreen;
    public TMP_Text endText;

    [Header("Parameters")]
    public bool won;

    private void Start()
    {
        skillMenuInitialisor = GetComponent<SkillMenuInitialisor>();

        endScreen.SetActive(false);

        won = false;

        DefaultState();
    }

    public void DefaultState()
    {
        skillMenu.SetActive(false);

        skillButton.SetActive(true);
        attackButton.SetActive(true);
        guardButton.SetActive(true);

        statusBars.SetActive(true);

        targetButtons.SetActive(false);

        
    }

    public void actionSkillPressed()
    {
        skillMenuInitialisor.InitialiseSkillMenu();

        skillButton.SetActive(false);
        attackButton.SetActive(false);
        guardButton.SetActive(false);

        skillMenu.SetActive(true);

        targetButtons.SetActive(false);
    }

    public void animationHappening()
    {
        skillMenu.SetActive(false);

        skillButton.SetActive(false);
        attackButton.SetActive(false);
        guardButton.SetActive(false);

        statusBars.SetActive(true);

        targetButtons.SetActive(false);
    }

    public void Targeting()
    {
        skillMenu.SetActive(false);

        skillButton.SetActive(false);
        attackButton.SetActive(false);
        guardButton.SetActive(false);

        statusBars.SetActive(true);

        targetButtons.SetActive(true);
    }

    public void Win()
    {
        if (won)
        {
            endText.text = "You Win";
            Debug.Log("wrote in text");
        }
        else
        {
            endText.text = "You Lose";
            Debug.Log("wrote in text");
        }


        endScreen.SetActive(true);
        Debug.Log("Set Active");

    }
}
