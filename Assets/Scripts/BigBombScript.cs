using UnityEngine;
using UnityEngine.Rendering;

public class BigBombScript : MonoBehaviour
{

    public float groundDisapear = -2.15f;
    public float gravityStrength = 9.0f;
    public Rigidbody bombRB;

    public GameObject dynPrefab;

    void Start()
    {
        bombRB = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        bombRB.linearVelocity = new Vector3(bombRB.linearVelocity.x, bombRB.linearVelocity.y + (-gravityStrength * Time.deltaTime), bombRB.linearVelocity.z);
        GroundDisapearCheck();
    }

    void GroundDisapearCheck()
    {
        if (transform.position.y < groundDisapear)
        {
            SpawnDyn(1.0f,2.5f,0.4f);
            SpawnDyn(-1.0f, 2.5f, 0.4f);
            SpawnDyn(1.0f, 3.0f, 0.1f);
            SpawnDyn(-1.0f, 3.0f, 0.1f);
            Destroy(gameObject);
        }
    }

    void SpawnDyn(float direction, float upMult,float sideMult)
    {
        DynomiteScript dynIns = Instantiate(dynPrefab, transform.position, dynPrefab.transform.rotation).GetComponent<DynomiteScript>();
        dynIns.upImpulse = dynIns.upImpulse * upMult;
        dynIns.sideInpulse = dynIns.sideInpulse * sideMult;
        dynIns.facingDirection = direction;
    }
}
