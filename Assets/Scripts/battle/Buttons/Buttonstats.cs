using System;
using UnityEngine;

public class Buttonstats : MonoBehaviour
{
    // i now only really have the variables i might need for this button

    public BattleHandler battleHandler;
    public SkillHandler skillHandler;

    public Element element;
    public skillCostType costType;
    public int skillCost;
    public string skillDesc;
    public int skillId;

    public void SkillSelection()
    {
        CostCheck();
    }

    private void CostCheck()
    {
        if (costType == skillCostType.sp)
        {
            // i need a global "current turn" thing on the battle handler tbh
            if (battleHandler.currentSp[battleHandler.currentTurn] > skillCost)
            {
                skillHandler.HandleSkill(skillId);
            }
            else
            {
                Debug.Log("ur too poor for that");
            }
        }
        else
        {
            if (battleHandler.currentHp[battleHandler.currentTurn] > skillCost)
            {
                skillHandler.HandleSkill(skillId);
            }
            else
            {
                Debug.Log("ur too poor for that");
            }
        }
    }
}