using UnityEngine;

public class Takahito_PlayerController : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private Takahito_StatusController statusController;

    //プレイヤーステータス
    [SerializeField]private int playerHp = 20; //HP
    [SerializeField]private int playerDefense = 0; //防御
    [SerializeField]private int cost = 8; //コスト
    [SerializeField] private int gold = 0;//ゴールド

    private int costReset = 8; //コストリセット用
    private int playerDefenseReset = 0; //防御リセット用

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //他スクリプトの宣言
        //statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    //プレイヤーに関するステータスを更新
    void Update()
    {
        //プレイヤーのHP,コスト、防御の更新
        statusController.PlayerStatus(playerHp, cost, playerDefense);
    }

    /*呼び出し用*/
    //防御力をあげる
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
    public void DefenseDecrease(int enemyAttack)
    {
        //防御力が攻撃力より高いときは防御力を減らすだけ
        if (enemyAttack < playerDefense)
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
    public void CostDecrease(int useCost)
    {
        cost -= useCost;
    }

    /*ターン終了呼び出し*/
    //防御のリセット
    public void DefenseReset()
    {
        playerDefense = playerDefenseReset;
    }

    //コストのリセット
    public void CostReset()
    {
        cost = costReset;
    }

    /*プレイヤーのステータスを参照するよう*/
    //プレイヤーHPチェック
    public int HpChack()
    {
        return playerHp;
    }

    //防御チェック
    public int DefenseChack()
    {
        return playerDefense;
    }

    //コストチェック
    public int CostChack()
    {
        return cost;
    }

    //ゴールド取得
    public void GetGold(int gl)
    {
        gold += gl;
        statusController.GoldUp(gold);
    }
    /*呼び出し用ここまで*/
}
