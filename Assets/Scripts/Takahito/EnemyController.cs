using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private BattleContollre battleContollre;

    //敵のHPバー
    [SerializeField] private Slider enemyHpUI;
    [SerializeField] private TextMeshProUGUI enemyHpText;
    [SerializeField] private RectTransform nameRect;
    [SerializeField] private Canvas nameCanvas;
    [SerializeField] private Canvas hpCanvas;
    [SerializeField] private Canvas attackSetCanvas;
    [SerializeField] private Vector2 offset;
    [SerializeField] private Image gaurd;
    [SerializeField] private TextMeshProUGUI defenseInt;

    //敵のエクセルデータ
    [SerializeField] private Enemy2 enemyData;
    [SerializeField] private EnemyBoss enemyBossData;

    //敵の画像
    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite[] enemySpriteList = new Sprite[14];
    [SerializeField] private Sprite[] bossSpriteList = new Sprite[14];
    //private List<EnemySpriteList> enemySpriteList = new List<EnemySpriteList>();
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private string spriteName; //画像

    //敵のステータス
    //名前
    private string enemyName;
    //敵の数
    private int minEnemyInt = 0;
    private int maxEnemyInt = 17;
    private int minBossInt = 0;
    private int maxBossInt = 4;
    //Hp
    private int enemyMaxHp; //HPバーに必要な最大値
    private int enemyHp; //HP
    //攻撃数値
    private int enemyAttack; //攻撃力
    private string enemyAttackSet; //次の攻撃変数
    //防御数値
    private int enemyGuard; //防御
    private int nowGuard = 0;
    //攻撃パターン変数
    private int attackPatterns = 0; //敵の攻撃パターン数
    private List<String> attackPatternList = new List<string>(); //攻撃パターンの種類
    private List<int> behaviorPatternrateList = new List<int>(); //攻撃パターンの確率
    [SerializeField] private List<Sprite> attackSetSprite = new List<Sprite>();
    [SerializeField] private Image attackSetImage;
    [SerializeField] private TextMeshProUGUI attackSetText;

    //ゴールド数値
    private int minGoldDrop = 5;
    private int maxGoldDrop = 16;

    //UI関係の位置の数値
    private Vector3 nameCanvasPosition = new Vector3(0, 10f, 0);
    private Vector3 attackSetCanvasPosition = new Vector3(0, 15f, 0);
    private Vector3 hpCanvasPosition = new Vector3(0, -10f, 0);
    private Vector3 gaurdPosition = new Vector3(-0.8f, 0, 0);

    private float bossnameCanvasPositionPlus = 1.3f;
    private float bossattackSetCanvasPositionPlus = 1.2f;

    //ダメージエフェクト
    private float interval = 0.1f;
    private int loop = 3;
    [SerializeField] private Sprite[] damageEffectSprites = new Sprite[0];
    [SerializeField]private SpriteRenderer _renderer;
    private Sequence seq;

    private string nowScene;
    string battleSceneName = "BattleScene";
    string bossSceneName = "BossScene";

    void Awake()
    {
        //敵ステータスの初期化
        if (SceneManager.GetActiveScene().name == battleSceneName)
        {
            EnemySetStart();
        }
        else if (SceneManager.GetActiveScene().name == bossSceneName)
        {
            EnemyBossSetStart();
        }
        else
        {
            Debug.Log("era");
            EnemySetStart();
        }
        
        //HPバーの設定
        enemyHpUI.maxValue = enemyMaxHp;
        enemyHpUI.value = enemyHp;
        enemyHpText.text = enemyHp.ToString();
        
        //名前の表示
        enemyNameText.text = enemyName;

        //敵の画像の設定
        if (SceneManager.GetActiveScene().name == battleSceneName)
        {
            my.sprite = EnemySetSprite(spriteName);
        }
        else if (SceneManager.GetActiveScene().name == bossSceneName)
        {
            my.sprite = BossSetSprite(spriteName);
        }
        else
        {
            Debug.Log("era");
            EnemySetStart();
        }
        

        //敵の攻撃設定
        AttackSet();
    }

    /*自分用*/
    //敵ステータスの初期化
    private void EnemySetStart()
    {
        int s = Random.Range(minEnemyInt, maxEnemyInt);
        //名前
        this.enemyName = enemyData.dataArray[s].Enemyname;
        //HPMax
        this.enemyMaxHp = enemyData.dataArray[s].Hp;
        //HP
        this.enemyHp = enemyData.dataArray[s].Hp;
        //アタック
        this.enemyAttack = enemyData.dataArray[s].Attack;
        //ディフェンス
        this.enemyGuard = enemyData.dataArray[s].Guard;
        //画像
        this.spriteName = enemyData.dataArray[s].Image;
        //アタックパターン
        this.attackPatterns = enemyData.dataArray[s].Attackpatterns;

        //アタックパターンを設定
        for (int i = 1; i <= attackPatterns; i++)
        {
            attackPatternList.Add((string)enemyData.dataArray[0].GetType().
                GetProperty($"Attackpattern{i}").GetValue(enemyData.dataArray[s]));
            behaviorPatternrateList.Add((int)enemyData.dataArray[0].GetType().
                GetProperty($"Attackpatternrate{i}").GetValue(enemyData.dataArray[s]));
        }
    }


    private void EnemyBossSetStart()
    {
        int s = Random.Range(minBossInt, maxBossInt);
        //名前
        this.enemyName = enemyBossData.dataArray[s].Enemyname;
        //HPMax
        this.enemyMaxHp = enemyBossData.dataArray[s].Hp;
        //HP
        this.enemyHp = enemyBossData.dataArray[s].Hp;
        //アタック
        this.enemyAttack = enemyBossData.dataArray[s].Attack;
        
        //ディフェンス
        this.enemyGuard = enemyBossData.dataArray[s].Guard;
        //画像
        this.spriteName = enemyBossData.dataArray[s].Image;
        //アタックパターン
        this.attackPatterns = enemyBossData.dataArray[s].Attackpatterns;

        //アタックパターンを設定
        for (int i = 1; i <= attackPatterns; i++)
        {
            attackPatternList.Add((string)enemyBossData.dataArray[0].GetType().
                GetProperty($"Attackpattern{i}").GetValue(enemyBossData.dataArray[s]));
            behaviorPatternrateList.Add((int)enemyBossData.dataArray[0].GetType().
                GetProperty($"Attackpatternrate{i}").GetValue(enemyBossData.dataArray[s]));
        }
    }
    //敵の画像の設定
    private Sprite EnemySetSprite(string spriteName)
    {
        switch (spriteName)
        {
            case "Slime":
                return enemySpriteList[0];
            case "LivingArmor":
                return enemySpriteList[1];
            case "WhiteCheese":
                return enemySpriteList[2];
            case "BlueCheese":
                return enemySpriteList[3];
            case "YellowCheese":
                return enemySpriteList[4];
            case "CamenSoldier":
                return enemySpriteList[5];
            case "ShadowLamp":
                return enemySpriteList[6];
            case "ObserBule":
                return enemySpriteList[7];
            case "skullFace":
                return enemySpriteList[8];
            case "Sorne":
                return enemySpriteList[9];
            case "Emrepolenter":
                return enemySpriteList[10];
            case "Connaisseur":
                return enemySpriteList[11];
            case "Roquepique":
                return enemySpriteList[12];
            case "DieuSwing":
                return enemySpriteList[13];
            case "Peintre Noir":
                return enemySpriteList[14];
            case "Mona Wisp":
                return enemySpriteList[15];
            case "ChiMerre":
                return enemySpriteList[16];
            default:
                Debug.Log(spriteName);
                return null;
        }
    }

    private Sprite BossSetSprite(string spriteName)
    {
        switch (spriteName)
        {
            case "BigSlime":
                return bossSpriteList[0];
            case "StreetNighter":
                return bossSpriteList[1];
            case "EmrepolenterΣ":
                return bossSpriteList[2];
            case "Le Roi du Palais":
                return bossSpriteList[3];
            default:
                Debug.Log(spriteName);
                return null;
        }
    }

    //次の攻撃設定
    private void AttackSet()
    {
        int percent = Random.Range(0, 101);
        for (int i = 0; i < attackPatterns; i++)
        {
            if (percent < behaviorPatternrateList[i])
            {
                switch (attackPatternList[i])
                {
                    case "ATK":
                        enemyAttackSet = "ATK";
                        attackSetImage.sprite = attackSetSprite[0];
                        attackSetText.text = enemyAttack.ToString();
                        return;
                    case "DEF":
                        enemyAttackSet = "DEF";
                        attackSetImage.sprite = attackSetSprite[1];
                        attackSetText.text = enemyGuard.ToString();
                        return;
                    default:
                        Debug.Log("エラー");
                        return;
                }
            }
        }
    }


    //敵のHPの更新
    private void EnemyHp(int enemyHp)
    {
        //HPの変数の更新
        this.enemyHp = enemyHp;
        enemyHpUI.value = enemyHp;
        enemyHpText.text = enemyHp.ToString();
        defenseInt.text = nowGuard.ToString();

    }

    //ゴールドのドロップ
    private void GoldDrop()
    {
        int i = Random.Range(minGoldDrop, maxGoldDrop);
        battleContollre.GoldGet(i);
    }

    private void Attack()
    {
        battleContollre.EnemyAttack(enemyAttack);
    }

    private void Guard()
    {
        nowGuard += enemyGuard;
        defenseInt.text = nowGuard.ToString();
    }
    /*自分用ここまで*/

    /*呼び出し用(public)*/
    //バトルコントローラーの宣言
    public void StartSet(BattleContollre battleContollre)
    {
        this.battleContollre = battleContollre;
    }

    //UI関係の位置をセット
    public void SetCanvasPosition(float pos)
    {
        if(SceneManager.GetActiveScene().name == battleSceneName)
        {
            nameCanvas.transform.localPosition = nameCanvasPosition;
            attackSetCanvas.transform.localPosition = attackSetCanvasPosition;
            hpCanvas.transform.localPosition = hpCanvasPosition;
            gaurd.transform.localPosition = gaurdPosition;
        }
        else if (SceneManager.GetActiveScene().name == bossSceneName)
        {
            nameCanvas.transform.localPosition = nameCanvasPosition * bossnameCanvasPositionPlus;
            attackSetCanvas.transform.localPosition = attackSetCanvasPosition * bossattackSetCanvasPositionPlus;
            hpCanvas.transform.localPosition = hpCanvasPosition;
            gaurd.transform.localPosition = gaurdPosition;
        }
        
    }

    //プレイヤーからの攻撃でHpを減少
    public void HpDecrease(int damage)
    {
        _renderer.sprite = damageEffectSprites[1];
        //防御してたら防した分だけ減らす
        if (nowGuard > 0)
        {
            if(nowGuard > damage)
            {
                nowGuard -= damage;
                damage = 0;
                _renderer.sprite = damageEffectSprites[0];
            }
            else
            {
                damage -= nowGuard;
                nowGuard = 0;
            }
        }
        //敵のHpを減らす
        this.enemyHp -= damage;
        EnemyHp(enemyHp);
        Debug.Log(enemyHp);
        //ダメージエフェクト
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendCallback(() => _renderer.enabled = true);
        seq.AppendInterval(interval);
        seq.AppendCallback(() => _renderer.enabled = false);
        seq.AppendInterval(interval);
        seq.SetLoops(loop);
        //敵のHpが0かどうか確認
        if (enemyHp <= 0)
        {
            //HPが0以下のときは敵を削除
            seq.Kill();
            seq = DOTween.Sequence();
            seq.AppendCallback(() => battleContollre.EnemyDie(this));
            seq.AppendCallback(() => GoldDrop());
            seq.AppendCallback(() => Destroy(this.gameObject));
        }
        seq.Play();

    }

    //敵の攻撃
    public void BehaviorPattern()
    {
        nowGuard = 0;
        defenseInt.text = nowGuard.ToString();
        switch (enemyAttackSet)
        {
            case "ATK":
                Attack();
                break;
            case "DEF":
                Guard();
                break;
            default:
                Debug.Log("エラー");
                break;
        }

        //次の攻撃をセット
        AttackSet();
    }
    /*呼び出し用ここまで*/
}
