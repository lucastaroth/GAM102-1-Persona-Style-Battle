using UnityEngine;

public class EntityAnim : MonoBehaviour
{
    public Animator mAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        mAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleEntityAnim(Anim anim)
    {
        if (mAnimator != null)
        {
            if (anim == Anim.atk)
            {
                mAnimator.SetTrigger("EntityAttacks");
            }
            else if (anim == Anim.dmg)
            {
                mAnimator.SetTrigger("EntityDamaged");
            }
            else if (anim == Anim.dead)
            {
                mAnimator.SetTrigger("EntityDies");
            }
        }
        else
        {
            Debug.Log("Animator is null how do i fix this thing");
        }
    }
}
