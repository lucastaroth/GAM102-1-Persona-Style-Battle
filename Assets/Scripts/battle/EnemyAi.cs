using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyAi : MonoBehaviour
{
    [Header("References")]
    public BattleHandler battleHandler;

    private int[] skills;

    private int target;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateArray();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnemyAttack()
    {
        // would put enemy AI logic here but i havent fully figured it out yet
        // i'll have it randomly select from its list of skills though
        // and then if it's a single target attack it'll randomly select a player character
        // to do its dastardly attack on
        // i'm so peak

        target = SelectTarget();

        battleHandler.HandleAttack(0, skills[Random.Range((int)0, (int)skills.Length)], target);
    }

    private void CreateArray()
    {
        skills = new int[9];
        skills[0] = -1;

        if (EntityToSkills.EntityToSkill.TryGetValue(0, out skillList skill))
        {
            for (int i = 0; i < 8; i++)
            {
                if (skill.skillArray[i] != 99) { skills[i + 1] = skill.skillArray[i]; }
            }
        }
        else
        {
            Invoke(nameof(CreateArray), 0.1f);
        }
    }

    private int SelectTarget()
    {
        int temp = Random.Range((int)1, (int)5);

        if (battleHandler.currentHp[temp] == 0)
        {
            SelectTarget();
        }

        return temp;
    }
}