using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private class RelicList
    {
        public int relicInt {  get; } 
        public string relicName { get; }
        public Sprite sprite { get; }
        public string relicEffect {  get; }

        public RelicList(int relicInt, string relicName, Sprite sprite, string relicEffect)
        {
            this.relicInt = relicInt;
            this.relicName = relicName;
            this.sprite = sprite;
            this.relicEffect = relicEffect;
        }
    }

    //ほかのスクリプト呼び出し
    [SerializeField] private TextController textController;
    [SerializeField] private BattleContollre battleController;

    //プレイヤーステータス
    [SerializeField]private int playerHp = 100; //HP
    [SerializeField]private int playerDefense = 0; //防御
    [SerializeField]private int cost = 8; //コスト
    [SerializeField] private int gold = 0;//ゴールド
    [SerializeField] private int plusATK = 0;//追加ダメージ

    //ステータスリセット
    private int costReset = 8; //コストリセット用
    private int playerDefenseReset = 0; //防御リセット用

    //レリックに関するデータ
    [SerializeField] private Relic relicData;
    [SerializeField] private Sprite[] relicSpriteList = new Sprite[0];
    private List<RelicList> relicList = new List<RelicList>();

    //ダメージエフェクト
    private float interval = 0.1f;
    private int loop = 3;
    [SerializeField] private Sprite[] damageEffectSprites = new Sprite[0];
    [SerializeField] private SpriteRenderer _renderer;
    private Sequence seq;

    private void Awake()
    {
        relicList.Add(new RelicList
        (relicData.dataArray[0].Relicint,
        relicData.dataArray[0].Relicname,
        relicSpriteList[0],
        relicData.dataArray[0].Reliceffect));

        //RunManager
        //Hpを更新する
        playerHp = RunManager.Instance.PlayerHp;
        //ゴールドを更新する
        gold = RunManager.Instance.PlayerGold;

        //戦闘開始時
        //プレイヤーのステータスを表示
        textController.StartSetText(playerHp, playerDefense, cost, gold);
        //レリックの表示
        if (relicList != null)
        {
            Debug.Log("レリック持ってる");
            for (int i = 0; i < relicList.Count; i++)
            {
                textController.GetRelic(
                    relicList[i].sprite
                        , relicList[i].relicName
                        , relicList[i].relicEffect
                        , relicList.Count
                        , battleController
                        );
            }
        }
        else
        {
            Debug.Log("レリック持ってない");

        }
    }

    /*呼び出し用*/
    /*EnemyControllerが呼び出す関数*/
    //敵からの攻撃でHpを減少
    public void HpDecrease(int decreaseInt)
    {
        playerHp -= decreaseInt;
        textController.PlayerHp(playerHp);
        _renderer.sprite = damageEffectSprites[0];
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendCallback(() => _renderer.enabled = true);
        seq.AppendInterval(interval);
        seq.AppendCallback(() => _renderer.enabled = false);
        seq.AppendInterval(interval);
        seq.SetLoops(loop);
        seq.Play();
        try
        {
            //RunManagerのプレイヤーhpを更新する
            RunManager.Instance.PlayerHp = playerHp;
    }
        catch
        { }
    }

    //敵からの攻撃を防ぐ防御
    public void DefenseDecrease(int enemyAttack)
    {
        //防御力が攻撃力より高いときは防御力を減らすだけ
        if (enemyAttack < playerDefense)
        {
            Debug.Log("防いだ");
            playerDefense -= enemyAttack;
            _renderer.sprite = damageEffectSprites[1];
        }
        else
        {
            Debug.Log("受けた");
            enemyAttack -= playerDefense;
            //playerDefense = 0;
            playerHp -= enemyAttack;
            _renderer.sprite = damageEffectSprites[2];
        }
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendCallback(() => _renderer.enabled = true);
        seq.AppendInterval(interval);
        seq.AppendCallback(() => _renderer.enabled = false);
        seq.AppendInterval(interval);
        seq.SetLoops(loop);
        seq.Play();

        textController.PlayerHp(playerHp);
        try
        {
            //RunManagerのプレイヤーhpを更新する
            RunManager.Instance.PlayerHp = playerHp;
        }
        catch
        { }
        return;
    }

    public void GetRelic(int relicNum)
    {
        relicList.Add(new RelicList
            (relicData.dataArray[relicNum].Relicint,
            relicData.dataArray[relicNum].Relicname,
            relicSpriteList[relicNum],
            relicData.dataArray[relicNum].Reliceffect));


        //SendMessage(relicData.dataArray[relicNum].Reliceffect, null, SendMessageOptions.DontRequireReceiver);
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
        try
        {
            //RunManagerのプレイヤーglを更新する
            RunManager.Instance.PlayerGold = gold;
    }
        catch
        {}
       
    }
    /*BattleControllerが呼び出す関数
     * 呼び出し用ここまで*/

    /*自分用(private)*/
    private void HpUpdeta()
    {

    }

    private void HpUp()
    {
        playerHp += 10;
        textController.PlayerHp(playerHp);
    }

    private void AttackUp()
    {
        Debug.Log("攻撃力があがった気がする");
    }
    /*自分用ここまで(private)*/
}
