using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BossManagerScript : MonoBehaviour
{
    public int currentPhase = 0;
    public float damageTaken = 0.0f;
    public float phase1Damage = 300.0f;
    public float phase2Damage = 300.0f;
    public float phase3Damage = 800.0f;

    public GameObject bossPrefabPhase1;
    public GameObject bossPrefabPhase2;

    private GameObject savedBoss1;
    private GameObject savedBoss2;

    public InputSystem_Actions controls;

    void Start()
    {
        controls = new InputSystem_Actions();
        controls.Enable();
        NextPhase();
    }

    // Update is called once per frame
    void Update()
    {
        NextPhaseCheck();

        if (currentPhase == 4 && controls.Player.Attack.triggered)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void NextPhaseCheck()
    {
        if (currentPhase == 1 && damageTaken > phase1Damage)
        {
            savedBoss1.GetComponent<BossBigFlyScript>().Death();
            NextPhase();
        }
        else if (currentPhase == 2 && damageTaken > phase2Damage)
        {
            //savedBoss2.GetComponent<SpearGuyBossScript>().Death();
            NextPhase();
        }
        else if (currentPhase == 3 && damageTaken > phase3Damage)
        {
            savedBoss1.GetComponent<BossBigFlyScript>().Death();
            savedBoss2.GetComponent<SpearGuyBossScript>().Death();
            NextPhase();
        }

    }

    void NextPhase()
    {
        currentPhase += 1;
        damageTaken = 0;
        if (currentPhase == 1)
        {
            savedBoss1 = Instantiate(bossPrefabPhase1);
        }
        else if (currentPhase == 2)
        {
            savedBoss2 = Instantiate(bossPrefabPhase2);
        }
        else if (currentPhase == 3)
        {
            savedBoss1 = Instantiate(bossPrefabPhase1);
            //savedBoss2 = Instantiate(bossPrefabPhase2);
        }
    }
}
