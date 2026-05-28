using NUnit.Framework.Internal;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class Takahito_EnemyController : MonoBehaviour
{
    //呼び出し用
    private Takahito_PlayerController playerController;
    private Takahito_StatusController statusController;

    private int enemyMaxHp = 10;
    private int enemyHp = 10;
    private int enemyAttack = 5;

    //テスト用
    private int intattack = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    void Update()
    {
        statusController.EnemyHp(enemyMaxHp, enemyHp);
    }


    /*呼び出し用(public)*/
    //敵の攻撃
    public void Attack()
    {
        if(playerController.defenseChack() <= 0)
        {
            playerController.HpDecrease(intattack);
        }
        else
        {
            playerController.defenseDecrease(intattack);
        }
        
    }

    public void HpDecrease(int damage)
    {
        enemyHp -= damage;
        if (enemyHp <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    /*呼び出し用ここまで*/


    /*自分用*/
    private bool costCheck()
    {
        if(playerController.costChack() <= 0)
        {
            return false;
        }
        return true;
    }
    /*自分用ここまで*/
}
