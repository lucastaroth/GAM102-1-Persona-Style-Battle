using System;
using System.Collections.Generic;
using UnityEngine;

// i make every enumerator known to man

public enum Element // setting elements
{
    phys,
    ice,
    fire,
    elec,
    wind,
    curse,
    bless,
    nul
}

public enum skillType
{
    attack,
    support,
    heal
}

public enum target
{
    party,
    enemy
}

public enum targetNum
{
    single,
    aoe
}
// why are there so many enums here
// can i make them private and still...
// access them through other scripts

public enum statChanges
{
    atk,
    def,
    spd,
    nul
}

public enum statState // for support skills
{
    pos,
    neg,
    nul
}

public enum skillCostType //crazy, i know, skills must have costs
{
    hp,
    sp
}

[Serializable] // making the big class of all of these things
public class skillStats
{
    public Element element;
    public skillType type;
    public target targetSide;
    public targetNum targetType;
    public int basenum;
    public statChanges suppChanges;
    public statState suppState;
    public skillCostType costType;
    public int skillCost;
    public string skillDesc;
}

[Serializable]
public class skillData // collating all the data into one class
{
    public string skillName;
    public skillStats skillstats;
}





public class Skills : MonoBehaviour
{


    // making a dictionary to add an id number to all the skills

    public static Dictionary<int, skillData> SkillsDatabase { get; private set; } // key is skill id, skilldata is all the stats associated


    private void Awake()
    {
        InitialiseSkillsDatabase();
    }

    private void InitialiseSkillsDatabase()
    {
        SkillsDatabase = new Dictionary<int, skillData>
        {
            // the most placeholder of skills ever
            // -- PLACEHOLDER --
            {
                0,
                new skillData
                {
                    skillName = "Burn",
                    skillstats = new()
                    {
                        element = Element.fire,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 50,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 5,
                        skillDesc = "A weak single-target fire attack. 5 SP"

                    }
                }
            },
            {
                1,
                new skillData
                {
                    skillName = "Shock",
                    skillstats = new()
                    {
                        element = Element.elec,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 50,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 5,
                        skillDesc = "A weak single-target electric attack. 5 SP"
                    }
                }
            },
            {
                2,
                new skillData
                {
                    skillName = "Freeze",
                    skillstats = new()
                    {
                        element = Element.ice,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 50,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 5,
                        skillDesc = "A weak single-target ice attack. 5 SP"
                    }
                }
            },
            {
                3,
                new skillData
                {
                    skillName = "Breeze",
                    skillstats = new()
                    {
                        element = Element.wind,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 50,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 5,
                        skillDesc = "A weak single-target wind attack. 5 SP"
                    }
                }
            },
            {
                4,
                new skillData
                {
                    skillName = "Kick",
                    skillstats = new()
                    {
                        element = Element.phys,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 50,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.hp,
                        skillCost = 50,
                        skillDesc = "A weak single-target physical attack. 50 HP"
                    }
                }
            },
            {
                5,
                new skillData
                {
                    skillName = "Heal",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.heal,
                        targetSide = target.party,
                        targetType = targetNum.single,
                        basenum = 50,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 8,
                        skillDesc = "A weak single-target heal. 8 SP"
                    }
                }
            },
            {
                6,
                new skillData
                {
                    skillName = "Attack Boost",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.support,
                        targetSide = target.party,
                        targetType = targetNum.single,
                        basenum = 0,
                        suppChanges = statChanges.atk,
                        suppState = statState.pos,
                        costType=skillCostType.sp,
                        skillCost = 7,
                        skillDesc = "A single-target boost in an ally's attack. 7 SP"
                    }
                }
            },
            {
                7,
                new skillData
                {
                    skillName = "Defense Boost",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.support,
                        targetSide = target.party,
                        targetType = targetNum.single,
                        basenum = 0,
                        suppChanges = statChanges.def,
                        suppState = statState.pos,
                        costType=skillCostType.sp,
                        skillCost = 7,
                        skillDesc = "A single-target boost in an ally's defense. 7 SP"
                    }
                }
            },
            {
                8,
                new skillData
                {
                    skillName = "Attack Decline",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.support,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 0,
                        suppChanges = statChanges.atk,
                        suppState = statState.neg,
                        costType=skillCostType.sp,
                        skillCost = 7,
                        skillDesc = "A single-target decline in an enemy's attack. 7 SP"
                    }
                }
            },
            {
                9,
                new skillData
                {
                    skillName = "Defense Decline",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.support,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 0,
                        suppChanges = statChanges.def,
                        suppState = statState.neg,
                        costType=skillCostType.sp,
                        skillCost = 7,
                        skillDesc = "A single-target decline in an enemy's defense. 7 SP"
                    }
                }
            },
            {
                10,
                new skillData
                {
                    skillName = "Big Heal",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.heal,
                        targetSide = target.party,
                        targetType = targetNum.aoe,
                        basenum = 45,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType=skillCostType.sp,
                        skillCost = 30,
                        skillDesc = "A whole party heal. 30 SP"
                    }
                }
            },
            {
                11,
                new skillData
                {
                    skillName = "Big Freeze",
                    skillstats = new()
                    {
                        element = Element.ice,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.aoe,
                        basenum = 45,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 18,
                        skillDesc = "A weak multi-target ice attack. 18 SP"
                    }
                }
            },
            {
                12,
                new skillData
                {
                    skillName = "Big Breeze",
                    skillstats = new()
                    {
                        element = Element.wind,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.aoe,
                        basenum = 45,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 18,
                        skillDesc = "A weak multi-target wind attack. 18 SP"
                    }
                }
            },
            {
                13,
                new skillData
                {
                    skillName = "Gust",
                    skillstats = new()
                    {
                        element = Element.wind,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 75,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 8,
                        skillDesc = "A medium single-target wind attack. 8 SP"
                    }
                }
            },
            {
                14,
                new skillData
                {
                    skillName = "Freezer",
                    skillstats = new()
                    {
                        element = Element.ice,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 75,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 8,
                        skillDesc = "A medium single-target ice attack. 8 SP"
                    }
                }
            },
            {
                15,
                new skillData
                {
                    skillName = "All Attack Boost",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.support,
                        targetSide = target.party,
                        targetType = targetNum.aoe,
                        basenum = 0,
                        suppChanges = statChanges.atk,
                        suppState = statState.pos,
                        costType=skillCostType.sp,
                        skillCost = 25,
                        skillDesc = "A party-wide boost in attack. 25 SP"
                    }
                }
            },
            {
                16,
                new skillData
                {
                    skillName = "All Defense Boost",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.support,
                        targetSide = target.party,
                        targetType = targetNum.aoe,
                        basenum = 0,
                        suppChanges = statChanges.def,
                        suppState = statState.pos,
                        costType=skillCostType.sp,
                        skillCost = 25,
                        skillDesc = "A party-wide boost in defense. 25 SP"
                    }
                }
            },
            {
                17,
                new skillData
                {
                    skillName = "Explode",
                    skillstats = new()
                    {
                        element = Element.fire,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 75,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 8,
                        skillDesc = "A medium single-target fire attack. 8 SP"
                    }
                }
            },
            {
                18,
                new skillData
                {
                    skillName = "Slash",
                    skillstats = new()
                    {
                        element = Element.phys,
                        type = skillType.attack,
                        targetSide = target.enemy,
                        targetType = targetNum.single,
                        basenum = 75,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.hp,
                        skillCost = 75,
                        skillDesc = "A medium single-target physical attack. 75 HP"
                    }
                }
            },
            {
                19,
                new skillData
                {
                    skillName = "Better Heal",
                    skillstats = new()
                    {
                        element = Element.nul,
                        type = skillType.heal,
                        targetSide = target.party,
                        targetType = targetNum.single,
                        basenum = 100,
                        suppChanges = statChanges.nul,
                        suppState = statState.nul,
                        costType = skillCostType.sp,
                        skillCost = 14,
                        skillDesc = "A medium single-target heal. 14 SP"
                    }
                }
            }

        };
    }
}
