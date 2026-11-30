using UnityEngine;

public class SkillHandler : MonoBehaviour
{
    public BattleHandler BattleHandler;

    public void HandleSkill(int skillID)
    {
        // minus the skill cost from the skill cost type of the entity using the skill
        // check skill type (attack, heal, support)
        // if attack you probably want to pass stuff over to the battle handler to handle the damage stuffs
        // if heal then honestly just change the hp values from this script
        // if support then also pass on to battle handler
        // that's probably it i can't really think of anything else

        if (Skills.SkillsDatabase.TryGetValue(skillID, out skillData skill))
        {
            if (skill.skillstats.type != skillType.heal)
            {
                if (skill.skillstats.costType == skillCostType.sp)
                {
                    BattleHandler.currentSp[BattleHandler.currentTurn] -= skill.skillstats.skillCost;
                }
                else
                {
                    BattleHandler.currentHp[BattleHandler.currentTurn] -= skill.skillstats.skillCost;
                }
            }

            // okei checking skill type now

            
            if (skill.skillstats.type == skillType.attack)
            {
                BattleHandler.HandleAttack(BattleHandler.currentTurn, skillID, 0);
            }
            else
            {
                BattleHandler.healSupportSkillId = skillID;
                BattleHandler.healSupportSkillType = skill.skillstats.type;
                BattleHandler.HealSupportSelected();
            }
        }
    }

    public void actionAttackPressed()
    {
        BattleHandler.HandleAttack(BattleHandler.currentTurn, -1, 0);
    }

    public void actionGuardPressed()
    {
        BattleHandler.GuardCharacter();
    }
}
