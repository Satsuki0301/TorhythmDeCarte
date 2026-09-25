using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyController : MonoBehaviour
{
    //private class EnemySpriteList
    //{
    //    public string spriteName { get; }
    //    public Sprite sprite { get; }

    //    public EnemySpriteList(string spriteName, Sprite sprite)
    //    {
    //        this.spriteName = spriteName;
    //        this.sprite = sprite;
    //    }
    //}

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
    [SerializeField] private Image defense;
    [SerializeField] private TextMeshProUGUI defenseInt;

    //敵のエクセルデータ
    [SerializeField] private Enemy enemyData;

    //敵の画像
    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite[] spriteList = new Sprite[14];
    //private List<EnemySpriteList> enemySpriteList = new List<EnemySpriteList>();
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private string spriteName; //画像

    //敵のステータス
    //名前
    private string enemyName;
    //Hp
    private int enemyMaxHp; //HPバーに必要な最大値
    private int enemyHp; //HP
    //攻撃数値
    private int enemyAttack; //攻撃力
    private string enemyAttackSet; //次の攻撃変数
    //防御数値
    private int enemyDefense; //防御
    private int nowDefense = 0;
    //攻撃パターン変数
    private int attackPatterns = 0; //敵の攻撃パターン数
    private List<String> attackPatternList = new List<string>(); //攻撃パターンの種類
    private List<int> behaviorPatternrateList = new List<int>(); //攻撃パターンの確率
    [SerializeField] private List<Sprite> attackSetSprite = new List<Sprite>();
    [SerializeField] private Image attackSetImage;
    [SerializeField] private TextMeshProUGUI attackSetText;

    //ダメージエフェクト
    private float interval = 0.1f;
    private int loop = 3;
    [SerializeField]private Renderer _renderer;
    private Sequence seq;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log(enemyHp);
        //enemySpriteList.Add(new EnemySpriteList(enemyData.dataArray[0].Enemyname, spriteList[0] ));
    }

    void Awake()
    {
        //敵ステータスの初期化
        SetStart();
        //HPバーの設定
        enemyHpUI.maxValue = enemyMaxHp;
        enemyHpUI.value = enemyHp;
        enemyHpText.text = enemyHp.ToString();
        
        //名前の表示
        enemyNameText.text = enemyName;
        
        //敵の画像の設定
        my.sprite = SetSprite(spriteName);

        //敵の攻撃設定
        AttackSet();
    }

    /*自分用*/
    //敵ステータスの初期化
    private void SetStart()
    {
        int s = Random.Range(0, 14);
        //名前
        this.enemyName = enemyData.dataArray[s].Enemyname;
        //HPMax
        this.enemyMaxHp = enemyData.dataArray[s].Hp;
        //HP
        this.enemyHp = enemyData.dataArray[s].Hp;
        //アタック
        this.enemyAttack = enemyData.dataArray[s].Attack;
        //ディフェンス
        this.enemyDefense = enemyData.dataArray[s].Debuff;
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

    //敵の画像の設定
    private Sprite SetSprite(string spriteName)
    {
        switch (spriteName)
        {
            case "Slime":
                return spriteList[0];
            case "LivingArmor":
                return spriteList[1];
            case "WhiteCheese":
                return spriteList[2];
            case "BlueCheese":
                return spriteList[3];
            case "YellowCheese":
                return spriteList[4];
            case "CamenSoldier":
                return spriteList[5];
            case "ShadowLamp":
                return spriteList[6];
            case "ObserBule":
                return spriteList[7];
            case "skullFace":
                return spriteList[8];
            case "Sorne":
                return spriteList[9];
            case "Emrepolenter":
                return spriteList[10];
            case "Connaisseur":
                return spriteList[11];
            case "Roquepique":
                return spriteList[12];
            case "DieuSwing":
                return spriteList[13];
            default:
                Debug.Log(spriteName);
                return null;
        }
    }

    //次の攻撃設定
    private void AttackSet()
    {
        int s = Random.Range(0, 101);
        for (int i = 0; i < attackPatterns; i++)
        {
            if (s < behaviorPatternrateList[i])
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
                        attackSetText.text = enemyDefense.ToString();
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
        defenseInt.text = nowDefense.ToString();

    }

    //ゴールドのドロップ
    private void GoldDrop()
    {
        int i = Random.Range(5, 16);
        battleContollre.GoldGet(i);
    }

    
    //private int RelicDrop()
    //{
    //    return Random.Range(0, 3);
    //}

    private void Attack()
    {
        battleContollre.EnemyAttack(enemyAttack);
    }

    private void Defense()
    {
        nowDefense += enemyDefense;
        defenseInt.text = nowDefense.ToString();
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
        nameCanvas.transform.localPosition = new Vector3(0, 10f, 0);
        attackSetCanvas.transform.localPosition = new Vector3(0, 15f, 0);
        hpCanvas.transform.localPosition = new Vector3(0, -10f, 0);
        defense.transform.localPosition = new Vector3(-0.8f, 0, 0);
    }

    //プレイヤーからの攻撃でHpを減少
    public void HpDecrease(int damage)
    {
        //防御してたら防した分だけ減らす
        if (nowDefense > 0)
        {
            damage -= nowDefense;
            if (damage < 0)
            {
                damage = 0;
            }
        }
        //敵のHpを減らす
        this.enemyHp -= damage;
        EnemyHp(enemyHp);
        Debug.Log(enemyHp);
        //HPが0以下のときは敵を削除
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendCallback(() => _renderer.enabled = true);
        seq.AppendInterval(interval);
        seq.AppendCallback(() => _renderer.enabled = false);
        seq.AppendInterval(interval);
        seq.SetLoops(loop);
        if (enemyHp <= 0)
        {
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
        nowDefense = 0;
        defenseInt.text = nowDefense.ToString();
        switch (enemyAttackSet)
        {
            case "ATK":
                Attack();
                break;
            case "DEF":
                Defense();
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
