using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private TextController textController;
    [SerializeField] private BattleContollre battleController;

    //プレイヤーステータス
    [SerializeField]private int playerHp = 100; //HP
    [SerializeField]private int playerGuard = 0; //防御
    [SerializeField]private int cost = 8; //コスト
    [SerializeField] private int gold = 0;//ゴールド
    [SerializeField] private int playerAttack = 0;//追加ダメージ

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

    private int relicListNum;

    private void Awake()
    {
        //レリックの表示
        //レリックの数を更新
        relicListNum = RunManager.Instance.RelicListNum;
        for (int i = 0; i < relicListNum; i++)
        {
            textController.GetRelic(
                            RunManager.Instance.HaveRelicData[i].RelicSprite
                                , RunManager.Instance.HaveRelicData[i].RelicName
                                , RunManager.Instance.HaveRelicData[i].RelicEffect
                                , RunManager.Instance.HaveRelicData[i].RelicInt
                                , i
                                , battleController
                                );
        }
        //RunManager
        //Hpを更新する
        playerHp = RunManager.Instance.PlayerHp;
        Debug.Log(playerHp.ToString() );
        //ゴールドを更新する
        gold = RunManager.Instance.PlayerGold;
        //防御の更新
        playerGuardReset = RunManager.Instance.PlayerGuardReset;
        Debug.Log(playerGuardReset.ToString());
        //攻撃の更新
        playerAttack = RunManager.Instance.PlayerAttackReset;
        Debug.Log(playerAttack.ToString());
        //コストの更新
        costReset = RunManager.Instance.CostReset;
        cost = RunManager.Instance.CostReset;
        Debug.Log(costReset.ToString());



        //RunManager.Instance.HaveRelicData.Count


        //戦闘開始時
        //プレイヤーのステータスを表示
        textController.StartSetText(playerHp, playerGuard,playerAttack, costReset, gold);
    }
    /*自分用(private)*/
    /*自分用ここまで(private)*/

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
    public void GuardDecrease(int enemyAttack)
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
    public void GuardReset()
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
    public int GuardChack()
    {
        return playerGuard;
    }

    //コストチェック
    public int CostChack()
    {
        return cost;
    }

    public int AttackUp()
    {
        return playerAttack;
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
}
