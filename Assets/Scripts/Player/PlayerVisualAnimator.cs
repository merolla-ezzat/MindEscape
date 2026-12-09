using UnityEngine;

public class PlayerVisualAnimator : MonoBehaviour
{
    Animator animator;
    CharacterController controller;

    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponentInParent<CharacterController>();
    }

    void Update()
    {
        if (animator == null || controller == null) return;

        Vector3 horizontalVel = controller.velocity;
        horizontalVel.y = 0f;
        bool isMoving = Time.timeScale > 0f && horizontalVel.sqrMagnitude > 0.04f;
        animator.SetBool(IsMovingHash, isMoving);
    }
}
