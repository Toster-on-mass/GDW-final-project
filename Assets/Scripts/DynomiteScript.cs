using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class DynomiteScript : MonoBehaviour
{

    public Rigidbody dynRB;
    public float upImpulse = 10.0f;
    public float sideInpulse = 10.0f;
    public float facingDirection = -1.0f;
    public float sideTheshold = 7.0f;
    public float bottomDirection = -2.7f;

    void Start()
    {
        dynRB = gameObject.GetComponent<Rigidbody>();
        dynRB.AddForce(new Vector3(sideInpulse * facingDirection, upImpulse, 0), ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        SideBounceCheck();
        BottomCheck();
    }

    void SideBounceCheck()
    {
        if (transform.position.x > sideTheshold)
        {
            dynRB.linearVelocity = new Vector3(-Mathf.Abs(dynRB.linearVelocity.x), dynRB.linearVelocity.y, dynRB.linearVelocity.z);
        }
        else if (transform.position.x < -sideTheshold)
        {
            dynRB.linearVelocity = new Vector3(Mathf.Abs(dynRB.linearVelocity.x), dynRB.linearVelocity.y, dynRB.linearVelocity.z);
        }
    }
    void BottomCheck()
    {
        if (transform.position.y < bottomDirection)
        {
            Destroy(gameObject);
        }
    }
}
