using System.Collections;
using UnityEngine;

public class BossBigFlyScript : MonoBehaviour
{

    // 0 - Idle
    // 1 - Dynamite
    // 2 - Big Bomb
    public int activeState = 0;

    public float attackWaitTime = 3.0f;

    public bool moving = true;
    public float bounceDistance = 7.0f;
    public float moveSpeed = 20.0f;
    public float moveDir = -1.0f;

    public GameObject dynPrefab;
    public GameObject bigBombPrefab;
    public Animator animator;
    public SpriteRenderer sprite;

    void Start()
    {
        ChangeState(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (moving)
        {
            Move();
        }
        GetSpriteDirection();
    }

    void ChangeState(int newState)
    {
        if (newState == 0)
        {
            StartCoroutine(WaitForNextAttack());
        }
        else if (newState == 1)
        {
            StartCoroutine(ThreeDropAttack());
        }
        else if (newState == 2)
        {
            StartCoroutine(BigBombAttack());
        }
    }

    void Move()
    {
        if (transform.position.x > bounceDistance)
        {
            moveDir = -1;
        }
        else if (transform.position.x < -bounceDistance)
        {
            moveDir = 1;
        }
        transform.Translate(new Vector3(1, 0, 0) * moveDir * moveSpeed * Time.deltaTime);

    }

    IEnumerator WaitForNextAttack()
    {
        yield return new WaitForSeconds(attackWaitTime + Random.Range(-0.5f,0.5f));

        ChangeState(Random.Range(1,3));
    }

    IEnumerator ThreeDropAttack()
    {
        animator.SetBool("AttackDyn", true);
        yield return new WaitForSeconds(0.8f);
        SpawnDyn();
        yield return new WaitForSeconds(0.8f);
        SpawnDyn();
        yield return new WaitForSeconds(0.8f);
        SpawnDyn();
        yield return new WaitForSeconds(0.8f);
        animator.SetBool("AttackDyn", false);
        ChangeState(0);
    }

    IEnumerator BigBombAttack()
    {
        moving = false;
        animator.SetBool("AttackBigBimb", true);
        yield return new WaitForSeconds(0.8f);
        SpawnBigBomb();
        yield return new WaitForSeconds(2.0f);
        animator.SetBool("AttackBigBimb", false);
        moving = true;
        ChangeState(0);
    }

    void SpawnDyn()
    {
        GameObject dymInt = Instantiate(dynPrefab,transform.position,dynPrefab.transform.rotation);
        dymInt.GetComponent<DynomiteScript>().facingDirection = moveDir;
    }

    void SpawnBigBomb()
    {
        GameObject bombInt = Instantiate(bigBombPrefab, transform.position + new Vector3(0, 2.0f, 0), bigBombPrefab.transform.rotation);
    }
    public void Death()
    {
        Destroy(gameObject);
    }

    void GetSpriteDirection()
    {
        if (moveDir > 0)
        {
            sprite.flipX = true;
        }
        else
        {
            sprite.flipX = false;
        }
    }
}
