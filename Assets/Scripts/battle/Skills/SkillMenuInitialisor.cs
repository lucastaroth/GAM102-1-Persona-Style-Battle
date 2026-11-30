using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;



// HOW I WANT THIS SCRIPT TO WORK
// i make function called InitialiseSkillMenu()^TM
// this function pulls values from the entity to skills and skills databases
// it sets all the buttons to different skills, and .SetActive(false) ones that are ID 99
// this function is called during skillPressed(), before hiding the other UI elements




public class SkillMenuInitialisor : MonoBehaviour
{
    [Header("References")]
    public BattleHandler battleHandler;

    [Header("UI Elements")]
    public GameObject[] skillButtons = new GameObject[8];
    public TMP_Text[] skillTexts = new TMP_Text[8];

    private int[] skillIDs = new int[8];




    public void InitialiseSkillMenu() // switched to it not being just entity 1
    {
        GetSkillIDs();
        
        for (int i = 0; i < skillButtons.Length; i++)
        {
            ShowSkill(skillIDs[i], skillButtons[i], skillTexts[i]);
        }
    }



    public void GetSkillIDs()
    {
        if (Skills.SkillsDatabase != null && EntityToSkills.EntityToSkill != null &&
           EntityToSkills.EntityToSkill.TryGetValue(battleHandler.currentTurn, out skillList skills))
        {
            for (int i = 0; i < skillIDs.Length; i++)
            {
                skillIDs[i] = skills.skillArray[i];
            }
        }
        else
        {
            Invoke(nameof(GetSkillIDs), 0.1f); // retrying getting databases up
            Debug.LogWarning("either SkillsDatabase or EntityToSkill didnt exist, will retry");
        }
    }

    public void ShowSkill(int skillID, GameObject skillButton, TMP_Text buttonText)
    {
        if (skillID != 99)
        {
            skillButton.SetActive(true);

            if (Skills.SkillsDatabase.TryGetValue(skillID, out skillData skillData))
            {
                buttonText.text = skillData.skillName;

                Buttonstats Bs = skillButton.GetComponent<Buttonstats>();

                Bs.element = skillData.skillstats.element; // passing on values to button to make skill effects easier
                Bs.costType = skillData.skillstats.costType;
                Bs.skillCost = skillData.skillstats.skillCost;
                Bs.skillDesc = skillData.skillstats.skillDesc;
                Bs.skillId = skillID;
            }
        }
        else
        {
            skillButton.SetActive(false);
        }
    }
}
