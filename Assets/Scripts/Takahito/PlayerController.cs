using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //private class RelicList
    //{
    //    public int relicInt {  get; } 
    //    public string relicName { get; }
    //    public Sprite sprite { get; }
    //    public string relicEffect {  get; }

    //    public RelicList(int relicInt, string relicName, Sprite sprite, string relicEffect)
    //    {
    //        this.relicInt = relicInt;
    //        this.relicName = relicName;
    //        this.sprite = sprite;
    //        this.relicEffect = relicEffect;
    //    }
    //}

    //ほかのスクリプト呼び出し
    [SerializeField] private TextController textController;
    [SerializeField] private BattleContollre battleController;

    //プレイヤーステータス
    [SerializeField]private int playerHp = 100; //HP
    [SerializeField]private int playerGuard = 0; //防御
    [SerializeField]private int cost = 8; //コスト
    [SerializeField] private int gold = 0;//ゴールド
    [SerializeField] private int plusATK = 0;//追加ダメージ

    //ステータスリセット
    private int costReset = 8; //コストリセット用
    private int playerGuardReset = 0; //防御リセット用

    //レリックに関するデータ
    //private int relicListNum;

    //ダメージエフェクト
    private float interval = 0.1f;
    private float guardInterval = 1f;
    private int loop = 3;
    [SerializeField] private Sprite[] damageEffectSprites = new Sprite[0];
    [SerializeField] private SpriteRenderer _renderer;
    private Sequence seq;

    private void Awake()
    {

        //RunManager
        //Hpを更新する
        playerHp = RunManager.Instance.PlayerHp;
        //ゴールドを更新する
        gold = RunManager.Instance.PlayerGold;
        //防御の更新
        playerGuardReset = RunManager.Instance.PlayerGuardReset;
        //攻撃の更新
        plusATK = RunManager.Instance.PlayerAttackReset;
        //コストの更新
        costReset = RunManager.Instance.CostReset;
        //レリックの数を更新
        //relicListNum = RunManager.Instance.RelicListNum;

        //戦闘開始時
        //プレイヤーのステータスを表示
        textController.StartSetText(playerHp, playerGuard, cost, gold);
        //レリックの表示
        if (RunManager.Instance.HaveRelicData.Count > 0)
        {
            Debug.Log("レリック持ってる");
            for (int i = 0; i < RunManager.Instance.HaveRelicData.Count; i++)
            {
                textController.GetRelic(
                    RunManager.Instance.HaveRelicData[i].RelicSprite
                        , RunManager.Instance.HaveRelicData[i].RelicName
                        , RunManager.Instance.HaveRelicData[i].RelicEffect
                        , i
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
        //プレイヤーのHPを減らす
        playerHp -= decreaseInt;
        //プレイヤーのテキストHPを更新
        textController.PlayerHp(playerHp);
        //ダメージエフェクトの画像を変化
        _renderer.sprite = damageEffectSprites[0];
        //ダメージエフェクト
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
        //プレイヤーの防御力がエネミーの攻撃力より高いときは防御力を減らすだけ
        if (enemyAttack < playerGuard)
        {
            Debug.Log("防いだ");
            playerGuard -= enemyAttack;
            //ダメージエフェクトの画像を変化
            _renderer.sprite = damageEffectSprites[1];
        }
        //プレイヤーの防御力が低いときはダメージを受ける
        else
        {
            
            Debug.Log("受けた");
            enemyAttack -= playerGuard;
            playerHp -= enemyAttack;
            //ダメージエフェクトの画像を変化
            _renderer.sprite = damageEffectSprites[2];
        }
        //ダメージエフェクト
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendCallback(() => _renderer.enabled = true);
        seq.AppendInterval(interval);
        seq.AppendCallback(() => _renderer.enabled = false);
        seq.AppendInterval(interval);
        seq.SetLoops(loop);
        seq.Play();
        //プレイヤーのテキストHPを更新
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
    /*EnemyControllerが呼び出す関数ここまで*/

    /*BattleControllerが呼び出す関数*/
    //防御力をあげる
    public void GuardUp(int guard)
    {
        guard = guard / 2;
        playerGuard += guard;
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendCallback(() => textController.PlayerGurad(playerGuard));
        seq.AppendInterval(guardInterval);
        seq.Play();
        //textController.PlayerDefense(playerGuard);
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
        playerGuard = playerGuardReset;
        textController.PlayerGurad(playerGuard);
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
        return playerGuard;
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
        textController.GoldUpdete(gold);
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
    /*自分用ここまで(private)*/
}
