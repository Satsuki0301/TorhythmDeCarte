using UnityEngine;

public class Takahito_PlayerController : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private Takahito_TextController textController;

    //プレイヤーステータス
    [SerializeField]private int playerHp = 20; //HP
    [SerializeField]private int playerDefense = 0; //防御
    [SerializeField]private int cost = 8; //コスト
    [SerializeField] private int gold = 0;//ゴールド

    private int costReset = 8; //コストリセット用
    private int playerDefenseReset = 0; //防御リセット用

    private void Awake()
    {
     textController.StartSetText(playerHp, playerDefense, cost, gold);   
    }

    /*呼び出し用*/
    /*EnemyControllerが呼び出す関数*/
    //敵からの攻撃でHpを減少
    public void HpDecrease(int decreaseInt)
    {
        playerHp -= decreaseInt;
        textController.PlayerHp(playerHp);
    }

    //敵からの攻撃を防ぐ防御
    public void DefenseDecrease(int decreaseInt)
    {
        //防御力が攻撃力より高いときは防御力を減らすだけ
        if (decreaseInt < playerDefense)
        {
            Debug.Log("防いだ");
            playerDefense -= decreaseInt;
            return;
        }
        else
        {
            Debug.Log("受けた");
            decreaseInt -= playerDefense;
            playerDefense = 0;
            playerHp -= decreaseInt;
            return;
        }
    }
    /*EnemyControllerが呼び出す関数ここまで*/

    /*BattleControllerが呼び出す関数*/
    //防御力をあげる
    public void DefenseUp(int defense)
    {
        playerDefense += defense;
        textController.PlayerDefense(playerDefense);
    }

    //カードを使用した時のコスト減少
    public void CostDecrease(int useCost)
    {
        cost -= useCost;
        textController.PlayerCost(cost);
    }
    /* ターン終了呼び出し*/
    //防御のリセット
    public void DefenseReset()
    {
        playerDefense = playerDefenseReset;
        textController.PlayerDefense(playerDefense);
    }

    //コストのリセット
    public void CostReset()
    {
        cost = costReset;
        textController.PlayerCost(cost);
    }
    /*ターン終了呼び出しここまで*/

    /*プレイヤーのステータスを参照する用*/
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
    /*プレイヤーのステータスを参照する用ここまで*/

    //ゴールド取得
    public void GetGold(int gl)
    {
        gold += gl;
        textController.GoldUp(gold);
    }
    /*BattleControllerが呼び出す関数
     * 呼び出し用ここまで*/

    private void HpUpdeta()
    {

    }
}
