using System.Collections;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public Vector2 direction = new Vector2();
    public float maxCharge = 1.0f;
    public float chargeJumpThreshold = 0.4f;
    public float chargeAmount = 0.0f;
    public float chargeIncrease = 0.5f;
    public Vector3 minimumScale = new Vector3(0.1f,0.1f,0.1f);
    public float speed = 10.0f;
    public bool fired = false;
    public float lastTime = 1.5f;
    public BoxCollider bulltetBoxCollider;
    public SpriteRenderer sprite;
    public float rotationSpeed = 300.0f;

    void Start()
    {
        bulltetBoxCollider = gameObject.GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (fired)
        {
            bulltetBoxCollider.enabled = true;
            FiredLogic();
            StartCoroutine(WaitForEnd());
        }
        else
        {
            bulltetBoxCollider.enabled = false;
            ChargeLogic();
        }
        RotateSprite();
    }

    void FiredLogic()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (fired)
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
            if (collision.gameObject.CompareTag("Ground"))
            {
                Destroy(gameObject);
            }
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (fired)
        {
            if (other.CompareTag("Boss"))
            {
                other.GetComponent<BossHurtbox>().TakeDamage(CalculateDamage());
                Destroy(gameObject);
            }
            
            if (other.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
            if (other.CompareTag("Ground"))
            {
                Destroy(gameObject);
            }
        }
    }

    void ChargeLogic()
    {
        chargeAmount += chargeIncrease * Time.deltaTime;
        if (chargeAmount > maxCharge)
        {
            chargeAmount = maxCharge;
        }
        transform.localScale = new Vector3(1.0f, 1.0f, 1.0f)*chargeAmount + minimumScale;
    }

    IEnumerator WaitForEnd()
    {
        yield return new WaitForSeconds(lastTime);
        Destroy(gameObject);
    }

    public float CalculateDamage()
    {
        return Mathf.Pow(4, ((chargeAmount * 3) + 1)); //(4)**((chargeAmount*3)+1)
    }

    void RotateSprite()
    {
        sprite.transform.Rotate(new Vector3(0, 0, rotationSpeed * Time.deltaTime * (+1.0f + (chargeAmount*3))));
    }
}
