using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerSpriteRenderer : MonoBehaviour
{
    private PlayerMovement movement;
    public SpriteRenderer spriteRenderer { get; private set; }
    public Animator animator { get; private set; }

    private void Awake()
    {
        movement = GetComponentInParent<PlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void LateUpdate()
    {
        if (animator != null) {
            animator.SetBool("Running", movement.running);
            animator.SetBool("Jumping", movement.jumping);
            animator.SetBool("Sliding", movement.sliding);
        }
    }

    private void OnEnable()
    {
        if (spriteRenderer != null) {
            spriteRenderer.enabled = true;
        }
    }

    private void OnDisable()
    {
        if (spriteRenderer != null) {
            spriteRenderer.enabled = false;
        }
    }
}
