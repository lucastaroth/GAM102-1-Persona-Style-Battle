using System;
using System.Collections.Generic;
using UnityEngine;

public enum AffinityType // setting affinities
{
    normal,
    weak,
    resist,
    nul, // spelling it like this to avoid using code null
    drain,
    rpl
}

public enum StatusEffects // for battlehandler script tbh
{
    nul,
    shocked,
    burning
}

[Serializable]
public class Stats
{
    public int lvl;
    public int hp;
    public int sp;
    public int st;
    public int ma;
    public int en;
    public int ag;
    public int lu;
}

[Serializable]
public class EntityData
{
    public string entityName;
    public Stats baseStats;

    public Dictionary<Element, AffinityType> elementalAffinities;
}

public class EntityAffinities : MonoBehaviour
{

    // file for entity stats 
    // dict. for weakness, resists, null, drain, stats
    // elements are phys, ice, fire, elec, wind, curse, bless for simplification
    // whoever's element is nulled or drained needs to be either a dual element...
    // or the healer of the team

    public static Dictionary<int, EntityData> StatsDatabase { get; private set; } // key is entity id, value is entity affinities + stats
                                                                           // hashtag i managed an embedded dictionary kind of i think
                                                                           // you know if you think about it hard enough

    private void Awake()
    {
        InitialiseStatsDatabase();
    }

    private void InitialiseStatsDatabase()
    {
        StatsDatabase = new Dictionary<int, EntityData>
        {
            // enemy entity gets marked with 0 because i said so
            // -- ENEMY --
            {
                0,
                new EntityData
                {
                    entityName = "Enemy",
                    baseStats = new() { lvl = 16, hp = 516, sp = 999, st = 14, ma = 28, en = 13, ag = 10, lu = 14 },

                    elementalAffinities = new()
                    {
                        { Element.phys, AffinityType.normal
                        },
                        { Element.fire, AffinityType.normal
                        },
                        { Element.ice, AffinityType.rpl
                        },
                        { Element.elec, AffinityType.normal
                        },
                        { Element.wind, AffinityType.drain
                        },
                        { Element.curse, AffinityType.resist
                        },
                        { Element.bless, AffinityType.normal
                        } // ice main with wind capabilities
                          // i'm thinking for player characters 
                          // the ice creature should be heals and
                          // the wind creature should be phys attack focused
                          // idk if i want to add the ability to use different items...
                          // yet but we'll see how it goes
                          // i should make technicals an available thing...
                          // if i'm not giving a readily available weakness to this guy
                    }
                }

            },
            // -- PLAYER CHARACTERS --
            {
                1,
                new EntityData
                {
                    entityName = "White", // wind guy that gets rendered useless and MUST use phys attacks
                    baseStats = new() {lvl = 15, hp = 215, sp = 120, st = 13, ma = 10, en = 11, ag = 10, lu = 8},

                    elementalAffinities = new()
                    {
                        { Element.phys, AffinityType.resist
                        },
                        { Element.fire, AffinityType.weak
                        },
                        { Element.ice, AffinityType.normal
                        },
                        { Element.elec, AffinityType.normal
                        },
                        { Element.wind, AffinityType.resist
                        },
                        { Element.curse, AffinityType.normal
                        },
                        { Element.bless, AffinityType.normal
                        } 
                    }
                }
            },
            {
                2,
                new EntityData
                {
                    entityName = "Red", // fire guy, magic guy, only good at one thing guy, relies heavily on luck and agility
                    baseStats = new() {lvl = 15, hp = 155, sp = 140, st = 10, ma = 13, en = 10, ag = 12, lu = 10},

                    elementalAffinities = new()
                    {
                        { Element.phys, AffinityType.normal
                        },
                        { Element.fire, AffinityType.resist
                        },
                        { Element.ice, AffinityType.normal
                        },
                        { Element.elec, AffinityType.normal
                        },
                        { Element.wind, AffinityType.normal
                        },
                        { Element.curse, AffinityType.weak
                        },
                        { Element.bless, AffinityType.normal
                        }
                    }
                }
            },
            {
                3,
                new EntityData
                {
                    entityName = "Green", // healer guy
                    baseStats = new() {lvl = 15, hp = 140, sp = 125, st = 11, ma = 11, en = 11, ag = 8, lu = 11},

                    elementalAffinities = new()
                    {
                        { Element.phys, AffinityType.normal
                        },
                        { Element.fire, AffinityType.normal
                        },
                        { Element.ice, AffinityType.resist
                        },
                        { Element.elec, AffinityType.normal
                        },
                        { Element.wind, AffinityType.weak
                        },
                        { Element.curse, AffinityType.normal
                        },
                        { Element.bless, AffinityType.normal
                        }
                    }
                }
            },
            {
                4,
                new EntityData
                {
                    entityName = "Blue", // electro guy, can use phys but isn't the strongest at it, has all the support skills
                    baseStats = new() {lvl = 15, hp = 210, sp = 115, st = 11, ma = 11, en = 10, ag = 11, lu = 6},

                    elementalAffinities = new()
                    {
                        { Element.phys, AffinityType.normal
                        },
                        { Element.fire, AffinityType.weak
                        },
                        { Element.ice, AffinityType.normal
                        },
                        { Element.elec, AffinityType.resist
                        },
                        { Element.wind, AffinityType.normal
                        },
                        { Element.curse, AffinityType.normal
                        },
                        { Element.bless, AffinityType.normal
                        }
                    }
                }
            },
        };
    }
}