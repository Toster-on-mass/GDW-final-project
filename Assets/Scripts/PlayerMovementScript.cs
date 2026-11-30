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
    public Vector2 VecAimingDirection = Vector2.right;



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
        LeftRightMovement();
    }

    void LeftRightMovement()
    {

        Vector2 inputDirection = controls.Player.Move.ReadValue<Vector2>();
        playerRB.linearVelocity = new Vector3(inputDirection.x*(moveSpeed*Time.deltaTime), playerRB.linearVelocity.y, playerRB.linearVelocity.z);
        VecAimingDirection = inputDirection;
        LRFacingDirection = inputDirection.x;
        Debug.Log(inputDirection);
    }
}
