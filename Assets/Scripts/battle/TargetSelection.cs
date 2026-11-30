using UnityEngine;

public class TargetSelection : MonoBehaviour
{
    [Header("References")]
    public BattleHandler battleHandler;

    [Header("Entity")]
    public int EntityId;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PassOnTarget()
    {
        battleHandler.HandleSupportHeal(EntityId);
    }
}
