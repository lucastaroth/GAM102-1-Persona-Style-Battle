using System;
using System.Runtime.CompilerServices;
using System.Linq;
using UnityEngine;
using Unity.VisualScripting;

public enum Anim
{
    idle,
    dmg,
    atk,
    dead
}


public class BattleHandler : MonoBehaviour
{
    [Header("References")]
    public DamageCalc DamageCalc;
    public UiController UiController;
    public EnemyAi EnemyAi;
    public CameraController CameraController;
    public AnimController AnimController;

    // 1. HP handler
    // 2. Turn order handler (calculated during Start())
    // calculated where highest AG > highest LU > highest ST
    [Header("HP SP stats")]
    public int[] maxHp = new int[5];
    public int[] currentHp = new int[5];
    public int[] maxSp = new int[5];
    public int[] currentSp = new int[5];

    [Header("Status Effects")]
    public StatusEffects[] statusEffect = new StatusEffects[5];
    public int[,] statBoosts = new int[5, 2];
    public int[,] statBoostTurns = new int[5, 2];
    public bool[] guardStatus = new bool[5];

    [Header("Turn Order")]
    public int[] turnOrder = new int[5];
    private int currentTurnIndex = 0;
    public int currentTurn { get; private set; }

    [Header("Misc Attributes")]
    public int healSupportSkillId;
    public skillType healSupportSkillType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            guardStatus[i] = false;
            statBoosts[i, 0] = 0;
            statBoosts[i, 1] = 0;
            statBoostTurns[i, 0] = 0;
            statBoostTurns[i, 1] = 0;
        }

        RetrieveMaxStats();
        SetStatusEffects();
        SetTurnOrder();
        NextTurn();
    }

    private void SetStatusEffects()
    {
        for (int i = 0; i < 5; i++)
        {
            statusEffect[i] = StatusEffects.nul;
        }
    }

    private void SetTurnOrder()
    {
        // array works in a [first turn, second turn, etc.] way

        var db = EntityAffinities.StatsDatabase;

        turnOrder = db.Keys
            .OrderByDescending(id => db[id].baseStats.ag)
            .ThenByDescending(id => db[id].baseStats.lu)
            .ThenByDescending(id => db[id].baseStats.st)
            .ToArray();
    }


    private void RetrieveMaxStats()
    {
        // this array just works in entityID order because other scripts call the variables
        if (EntityAffinities.StatsDatabase != null)
        {
            for (int i = 0; i < 5; i++)
            {
                if (EntityAffinities.StatsDatabase.TryGetValue(i, out EntityData entity))
                {
                    maxHp[i] = entity.baseStats.hp;
                    maxSp[i] = entity.baseStats.sp;

                    currentHp[i] = entity.baseStats.hp;
                    currentSp[i] = entity.baseStats.sp; 
                }
            }
        }
        else
        {
            Invoke(nameof(RetrieveMaxStats), 0.1f); // retrying getting databases up
            Debug.LogWarning("EntityAffinities didnt exist, will retry");
        }
    }






// -- ATTACK HANDLING --






    public void HandleAttack(int userEntityId, int skillId, int targetEntityId)
    {
        if (targetEntityId == 5) // target is 5 if it's an aoe attack
        {
            for (int i = 1; i < 5; i++)
            {
                Attack(0, skillId, i); // only putting userEntityId as 0 because
                                       // the only character using AOE attacks specifically
                                       // is the enemy
            }
        }
        else
        {
            Attack(userEntityId, skillId, targetEntityId);
        }

        NextTurn();
    }



    private void Attack(int userEntityId, int skillId, int targetEntityId)
    {
        if (skillId == -1 && EntityAffinities.StatsDatabase.TryGetValue(targetEntityId, out EntityData targetedEntity))
        {

            AnimController.HandleAnim(Anim.atk, userEntityId);
            var skillElement = Element.phys;
            var affinity = targetedEntity.elementalAffinities[skillElement];

            if (affinity == AffinityType.rpl)
            {
                currentHp[userEntityId] = Mathf.Clamp(currentHp[userEntityId] - DamageCalc.CalculateDamage(userEntityId, skillId, targetEntityId),
                    0, maxHp[userEntityId]);

                AnimController.HandleAnim(Anim.dmg, userEntityId);

                if (currentHp[userEntityId] == 0)
                {
                    entityToKill = userEntityId;
                    Invoke(nameof(InvokeDeath), 1f);
                }
            }
            else
            {
                currentHp[targetEntityId] = Mathf.Clamp(currentHp[targetEntityId] - DamageCalc.CalculateDamage(userEntityId, skillId, targetEntityId),
                    0, maxHp[targetEntityId]);

                AnimController.HandleAnim(Anim.dmg, targetEntityId);

                if (currentHp[targetEntityId] == 0)
                {
                    entityToKill = targetEntityId;
                    Invoke(nameof(InvokeDeath), 1f);
                }
            }
        }
        else
        {

            if (EntityAffinities.StatsDatabase.TryGetValue(targetEntityId, out EntityData targetEntity) && Skills.SkillsDatabase.TryGetValue(skillId, out skillData skill))
            {

                AnimController.HandleAnim(Anim.atk, userEntityId);
                var skillElement = skill.skillstats.element;

                var affinity = targetEntity.elementalAffinities[skillElement];

                if (affinity == AffinityType.rpl)
                {
                    currentHp[userEntityId] = Mathf.Clamp(currentHp[userEntityId] - DamageCalc.CalculateDamage(userEntityId, skillId, targetEntityId),
                        0, maxHp[userEntityId]);
                    AnimController.HandleAnim(Anim.dmg, userEntityId);

                    if (currentHp[userEntityId] == 0)
                    {
                        entityToKill = userEntityId;
                        Invoke(nameof(InvokeDeath), 1f);
                    }
                }
                else
                {
                    currentHp[targetEntityId] = Mathf.Clamp(currentHp[targetEntityId] - DamageCalc.CalculateDamage(userEntityId, skillId, targetEntityId),
                        0, maxHp[targetEntityId]);
                    AnimController.HandleAnim(Anim.dmg, targetEntityId);

                    if (currentHp[targetEntityId] == 0)
                    {
                        entityToKill = targetEntityId;
                        Invoke(nameof(InvokeDeath), 1f);
                    }
                }
            }
            else
            {
                Debug.Log("something's gone wrong with getting databases, which shouldn't happen. should probably look into that one");
            }
        }
    }





    // -- HEAL / SUPPORT HANDLING --



    public void HealSupportSelected()
    {
        bool allowHeal = false;
        // check for heal or support first

        // if HEAL

        // check for all ally Hp being max Hp
        // if not all are, check for skillID being an all heal skill
        // if not an all heal skill, switch camera angle and ui for target selection
        // if all heal skill, HandleSupportHeal(5)
        // deduct cost

        if (healSupportSkillType == skillType.heal)
        {
            for (int i = 1; i < 5; i++)
            {
                if (currentHp[i] != maxHp[i])
                {
                    allowHeal = true;
                }
            }

            if (!allowHeal)
            {
                UiController.actionSkillPressed();
            }
            else
            {
                if(Skills.SkillsDatabase.TryGetValue(healSupportSkillId, out skillData skill))
                {
                    if (skill.skillstats.targetType == targetNum.aoe)
                    {
                        HandleSupportHeal(5);


                        if (skill.skillstats.costType == skillCostType.sp)
                        {
                            currentSp[currentTurn] -= skill.skillstats.skillCost;
                        }
                        else
                        {
                            currentHp[currentTurn] -= skill.skillstats.skillCost;
                        }
                    }
                    else
                    {
                        CameraController.TargetSelectionSwitch();
                        UiController.Targeting();
                    }

                    
                }
            }
        }
        else
        {
            // check if target is enemy or ally
            // if enemy, HandleSupportHeal(0)
            // if ally, targetselectionswitch()

            if (Skills.SkillsDatabase.TryGetValue(healSupportSkillId, out skillData skill))
            {
                if (skill.skillstats.targetSide == target.enemy)
                {
                    HandleSupportHeal(0);
                }
                else if (skill.skillstats.targetType == targetNum.aoe)
                {
                    if (skill.skillstats.costType == skillCostType.sp)
                    {
                        currentSp[currentTurn] -= skill.skillstats.skillCost;
                    }
                    else
                    {
                        currentHp[currentTurn] -= skill.skillstats.skillCost;
                    }
                    HandleSupportHeal(5);
                }
                else
                {
                    CameraController.TargetSelectionSwitch();
                    UiController.Targeting();
                }
            }
        }
    }


    public void HandleSupportHeal(int TargetEntityId)
    {
        bool actionTaken = false;


        // logic for HEAL specifically ->
        // check if TargetEntityId is 5 and then heal everyone for basenum if so
        // check if TargetEntityId has max hp
        // if not, go ahead with healing
        // if so, HealSupportSelected()

        if (Skills.SkillsDatabase.TryGetValue(healSupportSkillId, out skillData skill))
        {
            if (skill.skillstats.type == skillType.heal)
            {
                if (TargetEntityId == 5)
                {
                    for (int i = 1; i < 5; i++)
                    {
                        currentHp[i] = Mathf.Clamp(currentHp[i] + skill.skillstats.basenum, 0, maxHp[i]);
                    }

                    AnimController.HandleAnim(Anim.atk, currentTurn);
                    actionTaken = true;
                }
                else
                {
                    if (currentHp[TargetEntityId] == maxHp[TargetEntityId] || currentHp[TargetEntityId] == 0)
                    {
                        Debug.Log("Different target");
                        HealSupportSelected();
                    }
                    else
                    {
                        currentHp[TargetEntityId] = Mathf.Clamp(currentHp[TargetEntityId] + skill.skillstats.basenum, 0, maxHp[TargetEntityId]);

                        if (skill.skillstats.costType == skillCostType.sp)
                        {
                            currentSp[currentTurn] -= skill.skillstats.skillCost;
                        }
                        else
                        {
                            currentHp[currentTurn] -= skill.skillstats.skillCost;
                        }
                        AnimController.HandleAnim(Anim.atk, currentTurn);
                        actionTaken = true;
                    }
            
                }
            }
            else
            {
                // support logic goes here

                if (TargetEntityId == 5)
                {
                    int whichStat = (skill.skillstats.suppChanges == statChanges.atk) ? 0 : 1;
                    int boost = (skill.skillstats.suppState == statState.neg) ? -1 : 1;

                    for (int i = 1; i < 5; i++)
                    {
                        statBoosts[i, whichStat] = Mathf.Clamp(statBoosts[i, whichStat] + boost, -1, 1);

                        statBoostTurns[i, whichStat] = (statBoosts[i, whichStat] == 0) ? 0 : 3;
                    }
                    AnimController.HandleAnim(Anim.atk, currentTurn);
                    actionTaken = true;
                }
                else
                {
                    if (currentHp[TargetEntityId] == 0)
                    {
                        Debug.Log("That thing is dead");
                        HealSupportSelected();
                    }

                    if (skill.skillstats.costType == skillCostType.sp)
                    {
                        currentSp[currentTurn] -= skill.skillstats.skillCost;
                    }
                    else
                    {
                        currentHp[currentTurn] -= skill.skillstats.skillCost;
                    }

                    // SUPPORT STUFF

                    int whichStat = (skill.skillstats.suppChanges == statChanges.atk) ? 0 : 1;
                    int boost = (skill.skillstats.suppState == statState.neg) ? -1 : 1;

                    statBoosts[TargetEntityId, whichStat] = Mathf.Clamp(statBoosts[TargetEntityId, whichStat] + boost, -1, 1);

                    statBoostTurns[TargetEntityId, whichStat] = (statBoosts[TargetEntityId, whichStat] == 0) ? 0 : 3;


                    AnimController.HandleAnim(Anim.atk, currentTurn);
                    actionTaken = true;
                }
            }
        }

        if (actionTaken)
        {
            NextTurn();
        }
    }

    private void UpdateStats()
    {
        var atkStat = statBoostTurns[currentTurn, 0];
        var defStat = statBoostTurns[currentTurn, 1];

        if (atkStat > 0)
        {
            atkStat -= 1;

            if (atkStat == 0)
            {
                statBoostTurns[currentTurn, 0] = 0;
            }
        }

        if (defStat > 0)
        {
            defStat -= 1;

            if (defStat == 0)
            {
                statBoostTurns[currentTurn, 1] = 0;
            }
        }

    }



    // -- GUARD HANDLING --

    public void GuardCharacter()
    {
        guardStatus[currentTurn] = true;

        NextTurn();
    }





    // -- TURN HANDLING --

    private bool initialTurnSet = false;


    public void NextTurn()
    {
        if (initialTurnSet)
        {
            currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Length;

            var entity = turnOrder[currentTurnIndex];

            if (currentHp[entity] == 0 && entity != 0)
            {
                CheckIfDead(false);
                NextTurn();
            }

            CheckIfDead(true);

            guardStatus[currentTurn] = false;

            Debug.Log("Next turn is EntityID " + entity);
        }


        UpdateStats();
        CheckIfDead(true);

        currentTurn = turnOrder[currentTurnIndex];
        guardStatus[currentTurn] = false;

        
        CameraController.turnCameraSwitch();


        UiController.DefaultState();

        if (currentTurn == 0)
        {
            EnemyAi.EnemyAttack();
        }


        if (!initialTurnSet) { initialTurnSet = true; }
    }



    // -- KILL STATE CHECK --

    private void CheckIfDead(bool enemy)
    {
        if (enemy)
        {
            if (currentHp[0] == 0)
            {
                UiController.won = true;

                CameraController.DeathOfEnemy();

                Invoke(nameof(InvokingEndState), 3f);

            }
        }
        else
        {
            bool notdeadyet = false;


            for (int i = 1; i < 5; i++)
            {
                

                if (currentHp[i] != 0)
                {
                    notdeadyet = true;
                }
            }

            if (!notdeadyet)
            {
                CameraController.TargetSelectionSwitch();

                Invoke(nameof(InvokingEndState), 3f);
            }
        }
    }

    private void InvokingEndState()
    {
        UiController.Win();
    }

    // -- INVOKE DEATH ANIM SORRY --

    int entityToKill;

    private void InvokeDeath()
    {
        AnimController.HandleAnim(Anim.dead, entityToKill);
    }



}
