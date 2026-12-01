using UnityEngine;

public class BossBigFlyScript : MonoBehaviour
{

    public bool moving = true;
    public float bounceDistance = 7.0f;
    public float moveSpeed = 20.0f;
    public float moveDir = -1.0f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (moving)
        {
            Move();
        }
    }

    void Move()
    {
        if (transform.position.x > bounceDistance)
        {
            moveDir *= -1;
        }
        else if (transform.position.x < -bounceDistance)
        {
            moveDir *= -1;
        }
        transform.Translate(new Vector3(1, 0, 0) * moveDir * moveSpeed * Time.deltaTime);

    }
}
