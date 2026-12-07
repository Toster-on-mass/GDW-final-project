using System.Collections;
using UnityEngine;

public class SpearGuyBossScript : MonoBehaviour
{
    // 0 - Idle
    // 1 - Dash
    // 2 - Jump Back
    public int activeState = 0;

    public float gravityStrength = 9.0f;
    public float jumpPower = 20.0f;
    public float jumpBackPower = 0.4f;
    public float dashSpeed = 25.0f;
    public float attackWaitTime = 2.0f;
    public float dashTime = 0.5f;
    public float jumpWaitTime = 0.3f;
    public bool doingGravity = true;
    public bool doingFriction = true;
    public float frictionAmount = 5.0f;
    public float floorPos = -2.0f;
    public float sideWalls = 7.5f;
    private Rigidbody bossRB;
    private PlayerMovementScript player;
    private float facingDir = 1.0f;

    void Start()
    {
        bossRB = gameObject.GetComponent<Rigidbody>();
        player = GameObject.Find("Player").GetComponent<PlayerMovementScript>();
        ChangeState(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (doingGravity)
        {
            GravityLogic();
        }
        if (doingFriction)
        {
            //FrictionLogic();
        }
        WallBounceLogic();
    }

    void GravityLogic()
    {
        bossRB.linearVelocity = new Vector3(bossRB.linearVelocity.x, bossRB.linearVelocity.y + (-gravityStrength * Time.deltaTime), bossRB.linearVelocity.z);
        if (transform.position.y < floorPos)
        {
            transform.position = new Vector3(transform.position.x, floorPos, transform.position.z);
        }
    }

    void FrictionLogic()
    {
        float frictionRatio = 1 / (1 - (Time.deltaTime * frictionAmount));
        bossRB.linearVelocity = new Vector3(bossRB.linearVelocity.x*frictionRatio,bossRB.linearVelocity.y,bossRB.linearVelocity.z);
    }

    void WallBounceLogic()
    {
        if (transform.position.x > sideWalls)
        {
            bossRB.linearVelocity = new Vector3(-Mathf.Abs(bossRB.linearVelocity.x), bossRB.linearVelocity.y, bossRB.linearVelocity.z);
        }
        else if (transform.position.x < -sideWalls)
        {
            bossRB.linearVelocity = new Vector3(Mathf.Abs(bossRB.linearVelocity.x), bossRB.linearVelocity.y, bossRB.linearVelocity.z);
        }
    }

    void ChangeState(int newState)
    {
        Debug.Log("State Change");
        if (newState == 0)
        {
            StartCoroutine(WaitForNextAttack());
        }
        else if (newState == 1)
        {
            GetNewDirection();
            StartCoroutine(DashAttack());
        }
        else if (newState == 2)
        {
            GetNewDirection();
            StartCoroutine(JumpBack());
        }
    }

    IEnumerator WaitForNextAttack()
    {
        doingGravity = true;
        doingFriction = true;
        //bossRB.linearVelocity = new Vector3(0, 0, 0);
        yield return new WaitForSeconds(attackWaitTime + Random.Range(-0.3f, 0.3f));

        int randNumber = Random.Range(1, 4);
        if (randNumber == 3)
        {
            ChangeState(2);
        }
        else
        {
            ChangeState(1);
        }
        //ChangeState(Random.Range(1, 3));
    }

    IEnumerator DashAttack()
    {
        doingGravity = false;
        doingFriction = true;
        //bossRB.linearVelocity = new Vector3(0,0,0);
        yield return new WaitForSeconds(0.4f);
        doingFriction = false;
        bossRB.linearVelocity = new Vector3(dashSpeed * facingDir, 0, bossRB.linearVelocity.z);
        yield return new WaitForSeconds(dashTime + Random.Range(-0.1f, 0.1f));
        ChangeState(0);
    }

    IEnumerator JumpBack()
    {
        doingGravity = true;
        doingFriction = false;
        bossRB.linearVelocity = new Vector3(0, 0, 0);
        bossRB.AddForce(new Vector3(jumpBackPower * -facingDir, jumpPower, 0), ForceMode.Impulse);
        yield return new WaitForSeconds(jumpWaitTime);

        int randNumber = Random.Range(1, 4);
        if (randNumber == 3)
        {
            ChangeState(1);
        }
        else
        {
            ChangeState(0);
        }
    }

    void GetNewDirection()
    {
        if (player.transform.position.x > transform.position.x)
        {
            facingDir = 1.0f;
        }
        else
        {
            facingDir = -1.0f;
        }
    }
}
