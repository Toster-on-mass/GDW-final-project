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
            StartCoroutine(ThreeDropAttack());
        }
        else if (newState == 2)
        {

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
        yield return new WaitForSeconds(attackWaitTime);
        ChangeState(1);
    }

    IEnumerator ThreeDropAttack()
    {
        Debug.Log("ThreeDrop");
        yield return new WaitForSeconds(0.8f);
        SpawnDyn();
        yield return new WaitForSeconds(0.8f);
        SpawnDyn();
        yield return new WaitForSeconds(0.8f);
        SpawnDyn();
        yield return new WaitForSeconds(0.8f);
        ChangeState(0);
    }

    void SpawnDyn()
    {
        GameObject dymInt = Instantiate(dynPrefab,transform.position,dynPrefab.transform.rotation);
        dymInt.GetComponent<DynomiteScript>().facingDirection = moveDir;
    }
}
