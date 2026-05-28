using UnityEngine;

public class Takahito_PlayerController : MonoBehaviour
{
    //やりたいこと
    //HPをマイナスにしない

    //ほかのスクリプト呼び出し
    private Takahito_StatusController statusController;

    //プレイヤーステータス
    private int playerHp = 5;
    private int playerDefense = 4;
    private int cost = 8;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    //プレイヤーに関するステータスを更新
    void Update()
    {
        statusController.PlayerStatus(playerHp, cost, playerDefense);
    }

    /*呼び出し用*/
    public void DefenseUp(int defense)
    {
        playerDefense += defense;
    }

    //敵からの攻撃でHpを減少
    public void HpDecrease(int enemyAttack)
    {
        playerHp -= enemyAttack;
    }

    //敵からの攻撃を防ぐ防御
    public void defenseDecrease(int enemyAttack)
    {
        if(enemyAttack < playerDefense)
        {
            Debug.Log("防いだ");
            playerDefense -= enemyAttack;
            return;
        }
        else
        {
            Debug.Log("受けた");
            enemyAttack -= playerDefense;
            playerDefense = 0;
            playerHp -= enemyAttack;
            return;
        }
    }

    //カードを使用した時のコスト減少
    public void costDecrease(int useCost)
    {
        cost -= useCost;
    }

    /*ターン終了呼び出し*/
    //防御のリセット
    public void defenseReset()
    {
        playerDefense = 0;
    }

    //コストのリセット
    public void costReset()
    {
        cost = 8;
    }

    /*プレイヤーのステータスを参照するよう*/
    //プレイヤーHPチェック
    public int hpChack()
    {
        return playerHp;
    }

    //防御チェック
    public int defenseChack()
    {
        return playerDefense;
    }

    //コストチェック
    public int costChack()
    {
        return cost;
    }
    /*呼び出し用ここまで*/
}
