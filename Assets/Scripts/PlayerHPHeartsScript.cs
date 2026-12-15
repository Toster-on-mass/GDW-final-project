using UnityEngine;

public class PlayerHPHeartsScript : MonoBehaviour
{
    public SpriteRenderer heart1;
    public SpriteRenderer heart2;
    public SpriteRenderer heart3;
    public SpriteRenderer heart4;
    public SpriteRenderer heart5;
    public Sprite fullHeartTexture;
    public Sprite hurtHeartTexture;
    void Start()
    {
        UpdateHP(5);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHP(int newHP)
    {
        if (newHP < 5)
        {
            heart5.sprite = hurtHeartTexture;
        }
        else
        {
            heart5.sprite = fullHeartTexture;
        }

        if (newHP < 4)
        {
            heart4.sprite = hurtHeartTexture;
        }
        else
        {
            heart4.sprite = fullHeartTexture;
        }

        if (newHP < 3)
        {
            heart3.sprite = hurtHeartTexture;
        }
        else
        {
            heart3.sprite = fullHeartTexture;
        }

        if (newHP < 2)
        {
            heart2.sprite = hurtHeartTexture;
        }
        else
        {
            heart2.sprite = fullHeartTexture;
        }

        if (newHP < 1)
        {
            heart1.sprite = hurtHeartTexture;
        }
        else
        {
            heart1.sprite = fullHeartTexture;
        }
    }
}
