using TMPro;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEngine;

public class DamageCalc : MonoBehaviour
{
    public int damage
    {
        get { return _damage; }
        set { _damage = Mathf.Clamp(value, -99999, 99999); }
    }
    private int _damage;

    public BattleHandler battleHandler;

    private int EDF;
    private int sPower;
    private Element elementType;
    private AffinityType affinity;
    private int cStat;

    private float variance;

    public int CalculateDamage(int userEntityId, int skillId, int targetEntityId)
    {

        // getting necessary values

        



        if (Skills.SkillsDatabase.TryGetValue(skillId, out skillData skill) && skillId != -1)
        {
            sPower = skill.skillstats.basenum;
            elementType = skill.skillstats.element;
        }
        else
        {
            elementType = Element.phys;
        }

        if (elementType == Element.fire || elementType == Element.elec) // finally working on technicals
        {
            int affectStatus = Random.Range(0, 100);

            if (affectStatus >= 75)
            {
                if (elementType == Element.fire)
                {
                    battleHandler.statusEffect[targetEntityId] = StatusEffects.burning;
                }
                else
                {
                    battleHandler.statusEffect[targetEntityId] = StatusEffects.shocked;
                }
            }
        }



        if (EntityAffinities.StatsDatabase.TryGetValue(targetEntityId, out EntityData targetEntity))
        {
            EDF = targetEntity.baseStats.en;
            affinity = targetEntity.elementalAffinities[elementType];
        }
        else
        {
            Debug.Log("so for some reason the stats on the enemy just can't be accessed");
        }



        if (EntityAffinities.StatsDatabase.TryGetValue(userEntityId, out EntityData userEntity))
        {
            if(elementType != Element.phys)
            {
                cStat = userEntity.baseStats.ma;
            }
            else
            {
                cStat = userEntity.baseStats.st;
            }
        }

        // doing base formula

        float temp;

        temp = Mathf.Sqrt((float)cStat / (float)EDF);

        Debug.Log(temp);

        if (skillId != -1)
        {
            temp = temp * 5 * Mathf.Sqrt(sPower);

            Debug.Log(temp);
        }

        if (userEntityId != 0) // 1.25x more damage for player characters
        {
            temp = temp * 1.25f;
        }

        // the big affinity multiplier

        if (affinity == AffinityType.weak)
        {
            temp *= 2;
        }
        else if (affinity == AffinityType.resist)
        {
            temp = temp * 0.5f;
        }
        else if (affinity == AffinityType.nul)
        {
            temp = 0;
        }
        else if (affinity == AffinityType.drain)
        {
            temp *= -1;
        }

        // guarding?

        if (battleHandler.guardStatus[targetEntityId])
        {
            temp = temp * 0.5f;

            battleHandler.guardStatus[targetEntityId] = false;
        }

        // def atk additions

        if (battleHandler.statBoosts[userEntityId, 0] == 1)
        {
            temp *= 1.25f;
        }
        if (battleHandler.statBoosts[userEntityId, 0] == -1)
        {
            temp *= 0.8f;
        }
        if (battleHandler.statBoosts[targetEntityId, 1] == 1)
        {
            temp *= 0.8f;
        }
        if (battleHandler.statBoosts[targetEntityId, 1] == -1)
        {
            temp *= 1.25f;
        }


        // ALL THERE'S LEFT IS TECHNICAL HANDLING
        // NEED A FUNCTION TO RANDOMLY APPLY STATUS
        // THEN NEED TO CHECK STATUS AGAINST CURRENT ELEMENT
        // THEN 2X DAMAGE IF ELEMENT HIT A TECHNICAL

        if (battleHandler.statusEffect[targetEntityId] == StatusEffects.burning && elementType == Element.elec)
        {
            temp *= 2;

            battleHandler.statusEffect[targetEntityId] = StatusEffects.nul;
        }
        if (battleHandler.statusEffect[targetEntityId] == StatusEffects.shocked && elementType == Element.fire)
        {
            temp *= 2;

            battleHandler.statusEffect[targetEntityId] = StatusEffects.nul;
        }



        variance = Random.Range(-0.05f, 0.05f);

        damage = (int)(temp + (variance * temp));

        Debug.Log("After base formula and variance your damage is " + damage);

            return damage;
    }

}
