using UnityEngine;

public class AnimController : MonoBehaviour
{
    public BattleHandler battleHandler;
    public EntityAnim[] entityAnim = new EntityAnim[5];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleAnim(Anim anim, int entity)
    {
        entityAnim[entity].HandleEntityAnim(anim);
    }
}
