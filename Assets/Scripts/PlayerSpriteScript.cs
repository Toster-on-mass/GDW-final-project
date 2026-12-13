using UnityEngine;

public class PlayerSpriteScript : MonoBehaviour
{
    public Animator animator;
    public PlayerMovementScript playerMovement;
    public PlayerProjectileAimerScript playerProjectile;
    public PlayerHurtbox playerHurtbox;
    public SpriteRenderer spriteRender;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetAnimationParamaters();
        GetFacingDirection();
        GetIFrameGrayness();
    }

    void GetAnimationParamaters()
    {
        // InAir
        if (playerMovement.OnGroundCheck())
        {
            animator.SetBool("InAir", false);
        }
        else
        {
            animator.SetBool("InAir", true);
        }

        // Moving

        if (playerMovement.playerRB.linearVelocity.x == 0)
        {
            animator.SetBool("Moving", false);
        }
        else
        {
            animator.SetBool("Moving", true);
        }

        // Charging
        if (playerProjectile.activeBullet == null)
        {
            animator.SetBool("Charging", false);
        }
        else
        {
            animator.SetBool("Charging", true);
        }

        // AimingUp/AimingDown
        float UDAimDir = playerProjectile.GetAimDir().y;
        if (UDAimDir > 0)
        {
            animator.SetBool("AimingUp", true);
        }
        else
        {
            animator.SetBool("AimingUp", false);
        }
        if (UDAimDir < 0)
        {
            animator.SetBool("AimingDown", true);
        }
        else
        {
            animator.SetBool("AimingDown", false);
        }
    }

    void GetFacingDirection()
    {
        if (playerMovement.LRFacingDirection > 0)
        {
            spriteRender.flipX = false;
        }
        else
        {
            spriteRender.flipX = true;
        }
    }

    void GetIFrameGrayness()
    {
        if (playerHurtbox.iFramesActive)
        {
            spriteRender.color = Color.gray6;
        }
        else
        {
            spriteRender.color = Color.white;
        }
    }
}
