using UnityEngine;

public class PlayerProjectileAimerScript : MonoBehaviour
{
    public float positionOffset = 1.0f;
    public Vector2 constantPositionOffset;
    public PlayerMovementScript playerMovement;

    public GameObject bulletPrefab;
    public BulletScript activeBullet;

    public InputSystem_Actions controls;

    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Enable();
    }
    private void OnDisable()
    {
        controls.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        GetPosition();
        BulletLogic();
    }

    void GetPosition()
    {
        Vector2 aimDir = GetAimDir();
        Vector3 transformOffset = new Vector3(aimDir.x, aimDir.y, 0) * positionOffset;
        transformOffset = new Vector3(transformOffset.x + constantPositionOffset.x, transformOffset.y + constantPositionOffset.y, 0);
        transform.position = playerMovement.gameObject.transform.position + transformOffset;
    }

    void BulletLogic()
    {
        if (controls.Player.Attack.triggered && activeBullet == null)
        {
            activeBullet = Instantiate(bulletPrefab).GetComponent<BulletScript>();
        }
        else if (controls.Player.Attack.WasReleasedThisFrame())
        {
            activeBullet.direction = GetAimDir();
            BulletJumpCheck();
            activeBullet.fired = true;
            activeBullet = null;
            
        }

        if (activeBullet != null)
        {
            activeBullet.transform.position = transform.position;
        }
    }

    public Vector2 GetAimDir()
    {
        Vector2 aimDir = playerMovement.vecAimingDirection;

        if (aimDir.x != 0 && aimDir.y != 0)
        {
            aimDir = new Vector2(0, aimDir.y);
        }

        // No direction or down on ground -> aim in last facing direction
        if (playerMovement.vecAimingDirection.y < 0 && playerMovement.OnGroundCheck())
        {
            aimDir = new Vector2(playerMovement.LRFacingDirection, 0);
        }
        else if (aimDir == Vector2.zero)
        {
            aimDir = new Vector2(playerMovement.LRFacingDirection, 0);
        }

        aimDir = Denormalize(aimDir);

        return aimDir;
    }

    void BulletJumpCheck()
    {
        Vector2 aimDir = GetAimDir();
        if (aimDir.y == -1.0f)
        {
            if (activeBullet.chargeAmount > activeBullet.chargeJumpThreshold)
            {
                playerMovement.DoJump();
                playerMovement.BulletBounceStart();
            }
        }
    }
    Vector2 Denormalize(Vector2 startingVec)
    {
        Vector2 newVec = new Vector2();

        if (startingVec.x > 0)
        {
            newVec = new Vector2(1, 0);
        }
        else if (startingVec.x < 0)
        {
            newVec = new Vector2(-1, 0);
        }

        if (startingVec.y > 0)
        {
            newVec = new Vector2(newVec.x, 1);
        }
        else if (startingVec.y < 0)
        {
            newVec = new Vector2(newVec.x, -1);
        }

        return newVec;
    }
}
