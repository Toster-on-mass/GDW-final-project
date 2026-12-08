using System.Collections;
using UnityEngine;

public class PlayerHurtbox : MonoBehaviour
{
    public bool iFramesActive = false;
    public float iFramesLength = 3.0f;
    public PlayerHPManagerScript playerHPManager;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Got Hit");
        if (!iFramesActive)
        {
            if (other.gameObject.CompareTag("Boss") || other.gameObject.CompareTag("DamageDealer"))
            {
                StartCoroutine(IFramesGotHit());
                if (other.gameObject.CompareTag("DamageDealer"))
                {
                    Destroy(other.gameObject);
                }
                playerHPManager.TakeDamage(1);
                Debug.Log("Got hit by hitbox");
            }
        }
        
    }

    IEnumerator IFramesGotHit()
    {
        iFramesActive = true;
        yield return new WaitForSeconds(iFramesLength);
        iFramesActive = false;
    }
}
