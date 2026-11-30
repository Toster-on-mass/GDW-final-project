using UnityEngine;

public class PlayerProjectileAimerScript : MonoBehaviour
{
    public float positionOffset = 1.0f;
    public PlayerMovementScript playerMovement;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetPosition();
    }

    void GetPosition()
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
        Vector3 transformOffset = new Vector3(aimDir.x, aimDir.y, 0) * positionOffset;
        transform.position = playerMovement.gameObject.transform.position + transformOffset;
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
