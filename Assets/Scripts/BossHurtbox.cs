using UnityEngine;

public class BossHurtbox : MonoBehaviour
{
    public BossManagerScript bossManager;

    void Start()
    {
        bossManager = GameObject.Find("BossManager").GetComponent<BossManagerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float damageAmount)
    {
        if (bossManager != null)
        {
            bossManager.damageTaken += damageAmount;
        }
    }
}
