using TMPro;
using UnityEngine;

public class PlayerHPManagerScript : MonoBehaviour
{
    public int currentHP = 5;
    public TextMeshProUGUI hpUILabel;
    public PlayerHPHeartsScript hpHearts;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damageAmount)
    {
        currentHP -= damageAmount;
        hpUILabel.text = "hp = " + currentHP;
        hpHearts.UpdateHP(currentHP);
    }
}
