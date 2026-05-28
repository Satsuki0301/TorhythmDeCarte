using NUnit.Framework.Internal;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class Takahito_EnemyController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private Takahito_PlayerController playerController;
    private Takahito_StatusController statusController;

    //敵のステータス
    private int enemyMaxHp = 10; //HPバーに必要な最大値
    private int enemyHp = 10; //HP
    private int enemyAttack = 5; //攻撃力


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
        //プレイヤーの防御力が0以下のときはHPを減らす
        if (playerController.defenseChack() <= 0)
        {
            playerController.HpDecrease(enemyAttack);
        }
        else
        {
            playerController.defenseDecrease(enemyAttack);
        }
        
    }

    //プレイヤーからの攻撃でHpを減少
    public void HpDecrease(int damage)
    {
        enemyHp -= damage;
        //HPが0以下のときは敵を削除
        if (enemyHp <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    /*呼び出し用ここまで*/


    /*自分用*/
    /*自分用ここまで*/
}
