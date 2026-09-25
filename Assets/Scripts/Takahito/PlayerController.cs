using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private class RelicList
    {
        public int relicId {  get; } 
        public string relicName { get; }
        public Sprite sprite { get; }
        public string relicEffect {  get; }

        public RelicList(int relicId, string relicName, Sprite sprite, string relicEffect)
        {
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

    private int costReset = 8; //コストリセット用
    private int playerDefenseReset = 0; //防御リセット用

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
        //RunManagerのHpを更新する
        playerHp = RunManager.Instance.PlayerHp;

        //RunManagerのゴールドを更新する
        gold = RunManager.Instance.PlayerGold;

        textController.StartSetText(playerHp, playerDefense, cost, gold);   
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
    public void DefenseDecrease(int decreaseInt)
    {
        //防御力が攻撃力より高いときは防御力を減らすだけ
        if (decreaseInt < playerDefense)
        {
            Debug.Log("防いだ");
            playerDefense -= decreaseInt;
            _renderer.sprite = damageEffectSprites[1];
        }
        else
        {
            Debug.Log("受けた");
            decreaseInt -= playerDefense;
            playerDefense = 0;
            playerHp -= decreaseInt;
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
        return;
    }

    public void GetRelic(int relicNum)
    {
        relicList.Add(new RelicList(relicData.dataArray[relicNum].Relicid,
            relicData.dataArray[relicNum].Relicname,
            relicSpriteList[relicNum],
            relicData.dataArray[relicNum].Reliceffect));

        textController.GetRelic(relicList[relicList.Count - 1].sprite
                                ,relicList[relicList.Count - 1].relicName
                                ,relicList[relicList.Count - 1].relicEffect
                                ,relicList.Count
                                ,battleController
                                );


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
            RunManager.Instance.PlayerGold = gl;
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
