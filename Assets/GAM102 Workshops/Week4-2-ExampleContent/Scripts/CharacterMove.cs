//This is a simple example script for us to add code for animation.

using UnityEngine;

public class CharacterMove : MonoBehaviour
{
    public Animator animator;
    public float speed = 4;

    void Update()
    {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");

        transform.position += new Vector3(hor, 0, ver) * speed * Time.deltaTime;

        bool isMoving = hor != 0 && ver != 0;
        animator.SetBool("ChangeIdleState", isMoving);
    }
}
