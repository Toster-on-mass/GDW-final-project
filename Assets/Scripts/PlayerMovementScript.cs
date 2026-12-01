using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : MonoBehaviour
{

    private Rigidbody playerRB;

    public float moveSpeed = 10.0f;
    public float jumpPower = 20.0f;
    public float gravityStrength = 9.0f;
    public float holdJumpGravityMult = 0.5f;
    public InputSystem_Actions controls;

    // To be used by the aiming of the player
    public float LRFacingDirection = 1;
    public Vector2 vecAimingDirection = Vector2.right;
    public bool bulletBounceSpaceHold = false;
    public float bulletBounceSpaceHoldTime = 0.3f;



    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Enable();
        playerRB = GetComponent<Rigidbody>();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        DoGravity();
        LeftRightMovement();
        if (controls.Player.Jump.triggered && OnGroundCheck())
        {
            DoJump();
        }
    }

    void LeftRightMovement()
    {

        Vector2 inputDirection = controls.Player.Move.ReadValue<Vector2>();
        inputDirection = Denormalize(inputDirection);
        playerRB.linearVelocity = new Vector3(inputDirection.x*(moveSpeed*Time.deltaTime), playerRB.linearVelocity.y, playerRB.linearVelocity.z);
        vecAimingDirection = inputDirection;
        if (inputDirection.x != 0)
        {
            LRFacingDirection = inputDirection.x;
        }
    }


    void DoGravity()
    {
        if ((controls.Player.Jump.IsPressed() || bulletBounceSpaceHold) && playerRB.linearVelocity.y > 0)
        {
            playerRB.linearVelocity = new Vector3(playerRB.linearVelocity.x, playerRB.linearVelocity.y + (-gravityStrength * holdJumpGravityMult * Time.deltaTime), playerRB.linearVelocity.z);
        }
        else
        {
            playerRB.linearVelocity = new Vector3(playerRB.linearVelocity.x, playerRB.linearVelocity.y + (-gravityStrength * Time.deltaTime), playerRB.linearVelocity.z);
        }
    }
    
    public void DoJump()
    {
        playerRB.linearVelocity = new Vector3(playerRB.linearVelocity.x, 0, playerRB.linearVelocity.z);
        playerRB.AddForce(new Vector3(0, jumpPower, 0),ForceMode.Impulse);
    }

    public bool OnGroundCheck()
    {
        return (transform.position.y < -2.0f);
    }

    public void BulletBounceStart()
    {
        bulletBounceSpaceHold = true;
        StartCoroutine(BulletBounceHoldTimer());
    }

    IEnumerator BulletBounceHoldTimer()
    {
        yield return new WaitForSeconds(bulletBounceSpaceHoldTime);
        bulletBounceSpaceHold = false;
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
