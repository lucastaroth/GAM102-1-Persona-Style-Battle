using System;
using System.Collections.Generic;
using UnityEngine;


// okay so how i want this to work is kind of like an array i guess
// i want there to be 8 possible slots for skills but they do not have to be ppopulated slots
// so maybe something like Tkey = EntityID and then i have a list sort of thing for skills
// skills of which are also connected by their skill ID maybe? i think it'd work
// just a case of somehow calling all of those when it comes to skill display and attacking
// but that's something to worry about later tbh


// maybe something like dict entitytoskills [EntityID, skillList]
// and then skillList is a class of 8 skills labelled skill1, skill2, etc.
// if they dont have 8 then it's null
// and then if the skill menu display sees a 99 then it stops iterating through the list maybe
// peak i'm so good at thinking


[Serializable]
public class skillList
{
    public int[] skillArray = new int[8];
}
public class EntityToSkills : MonoBehaviour
{

    public static Dictionary<int, skillList> EntityToSkill { get; private set; } // key is entityID, skillList connects these

    private void Awake()
    {
        InitialiseEntityToSkillsDatabase();
    }

    private void InitialiseEntityToSkillsDatabase()
    {
        EntityToSkill = new Dictionary<int, skillList>
        {
            // -- ENEMY GUY --
            {
                0,
                new skillList
                {
                    skillArray = new int[] {12, 11, 3, 2, 13, 14, 4, 99}

                }
            },
            { // WHITE
                1,
                new skillList
                {
                   skillArray = new int[] {3, 4, 13, 18, 6, 9, 99, 99} // 5 is here just to test, should change back to 99 later

                }
            },
            { // RED
                2,
                new skillList
                {
                    skillArray = new int[] {0, 5, 17, 1, 7, 99, 99, 99}

                }
            },
            { // GREEN
                3,
                new skillList
                {
                    skillArray = new int[] {2, 5, 10, 8, 4, 19, 99, 99}

                }
            },
            { // BLUE
                4,
                new skillList
                {
                    skillArray = new int[] {1, 4, 6, 15, 16, 8, 9, 99}

                }
            },
        };
    }

}