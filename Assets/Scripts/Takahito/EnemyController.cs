using NUnit.Framework;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyController : MonoBehaviour
{
    private class EnemySpriteList
    {
        public string spriteName { get; }
        public Sprite sprite { get; }

        public EnemySpriteList(string spriteName, Sprite sprite)
        {
            this.spriteName = spriteName;
            this.sprite = sprite;
        }
    }

    //ほかのスクリプト呼び出し
    private BattleContollre battleContollre;
    //敵のHPバー
    [SerializeField] private Slider enemyHpUI;
    [SerializeField] private TextMeshProUGUI enemyHpText;
    [SerializeField] private RectTransform nameRect;
    [SerializeField] private Canvas nameCanvas;
    [SerializeField] private Canvas hpCanvas;
    [SerializeField] private Vector2 offset;

    //敵のエクセルデータ
    [SerializeField] private Enemy enemyData;

    //敵の画像
    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite[] spriteList = new Sprite[14];
    private List<EnemySpriteList> enemySpriteList = new List<EnemySpriteList>();
    [SerializeField] private TextMeshProUGUI enemyNameText;


    [SerializeField] Camera mainCam;
    //敵のステータス
    private string enemyName;
    private int enemyMaxHp; //HPバーに必要な最大値
    private int enemyHp; //HP
    private int enemyAttack; //攻撃力
    private int enemyDefense;
    [SerializeField] private string spriteName; //画像
    private int attackPatterns = 0;
    private List<String> attackPatternList = new List<string>();
    private List<int> behaviorPatternrateList = new List<int>();

    float test = 0;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log(enemyHp);
        enemySpriteList.Add(new EnemySpriteList(enemyData.dataArray[0].Enemyname, spriteList[0] ));
        Debug.Log(enemySpriteList[0].spriteName);
        Debug.Log(enemySpriteList[0].sprite);
    }

    // Update is called once per frame
    void Update()
    {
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
    }


    /*呼び出し用(public)*/
    //バトルコントローラーの宣言
    public void StartSet(BattleContollre battleContollre)
    {
        this.battleContollre = battleContollre;
        Debug.Log(battleContollre);
    }

    //敵の攻撃
    public void BehaviorPattern()
    {
        int s = Random.Range(1, 101);
        for (int i = 0; i < attackPatterns; i++)
        {
            if (s < behaviorPatternrateList[i])
            {
                switch (attackPatternList[i])
                {
                    case "ATK":
                        Attack();
                        return;
                    case "DEF":
                        Defense();
                        return;
                    default:
                        Debug.Log("エラー");
                        return;
                }
            }
        }
        
    }

    //プレイヤーからの攻撃でHpを減少
    public void HpDecrease(int damage)
    {
        this.enemyHp -= damage;
        EnemyHp(enemyHp);
        //HPが0以下のときは敵を削除
        if (enemyHp <= 0)
        {
            battleContollre.EnemyDie(this);
            GoldDrop();
            battleContollre.RelicDrop(RelicDrop());
            Destroy(this.gameObject);
        }
    }
    /*呼び出し用ここまで*/


    /*自分用*/
    //敵ステータスの初期化
    private void SetStart()
    {
        int s = Random.Range(0, 13);
        //名前
        this.enemyName = enemyData.dataArray[s].Enemyname;
        //HPMax
        this.enemyMaxHp = enemyData.dataArray[s].Hp;
        //this.enemyMaxHp = enemyData.dataArray[s].Hp * 10;
        //HP
        this.enemyHp = enemyData.dataArray[s].Hp;
        //this.enemyHp = enemyData.dataArray[s].Hp * 10;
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

        //enemyHpText.transform.SetParent(this.transform, false);
        //enemyHpText.transform.localPosition = new Vector3(0, 2.0f, 0);
        //enemyHpUI.transform.SetParent(this.transform, false);
        //enemyHpUI.transform.localPosition = new Vector3(0, 2.0f, 0);

        //for (int i = 1; i <= s; i++)
        //{
        //    Vector3 pos = new Vector3(
        //        (enemyAreaMax.transform.position.x - enemyAreaMin.transform.position.x) / (s + 1) * i + enemyAreaMin.transform.position.x
        //        , enemyArea.transform.position.y
        //        , 0);
        //}

        Debug.Log(my.transform.position.x);
        //Vector2 pos = textRect.anchoredPosition;
        //pos.y += offsetY;
        //textRect.anchoredPosition = pos;

        //enemyHpText.transform.position =
        //    new Vector3(0
        //    , 0
        //    , 0f);
        //enemyHpUI.transform.localPosition =
        //    new Vector3(0
        //    , 0
        //    , 0f);
        ////enemyHpText.transform.localPosition =
        ////    new Vector3(my.transform.position.x
        ////    , my.transform.position.y - 60
        ////    , 0f);
        //enemyNameText.transform.localPosition =
        //    new Vector3(this.transform.position.x * 30
        //    , 150f
        //    , 0f);
    }

    public void SetCanvasPosition(float pos)
    {
        nameCanvas.transform.localPosition = new Vector3(0, 15f, 0);
        hpCanvas.transform.localPosition = new Vector3(0, -15f, 0);
    }

    //敵のHPの更新
    private void EnemyHp(int enemyHp)
    {
        //HPの変数の更新
        this.enemyHp = enemyHp;
        enemyHpUI.value = enemyHp;
        enemyHpText.text = enemyHp.ToString();
        
    }

    //敵の画像の設定
    private Sprite SetSprite(string spriteName)
    {
        switch (spriteName)
        {
            case "Slime":
                return spriteList[0];
            case "BigSlime":
                return spriteList[1];
            case "LivingArmor":
                return spriteList[2];
            case "WhiteCheese":
                return spriteList[3];
            case "BlueCheese":
                return spriteList[4];
            case "YellowCheese":
                return spriteList[5];
            case "CamenSoldier":
                return spriteList[6];
            case "ShadowLamp":
                return spriteList[7];
            case "StreetLight":
                return spriteList[8];
            case "ObserBule":
                return spriteList[9];
            case "skullFace":
                return spriteList[10];
            case "pistol":
                return spriteList[11];
            case "Venus":
                return spriteList[12];

            default:
                Debug.Log(spriteName);
                return null;
        }
    }

    //ゴールドのドロップ
    private void GoldDrop()
    {
        int i = Random.Range(1, 16);
        battleContollre.GoldGet(i);
    }

    private int RelicDrop()
    {
        return Random.Range(0, 3);
    }

    private void Attack()
    {
        battleContollre.EnemyAttack(enemyAttack);
    }

    private void Defense()
    {
        Debug.Log("防ぐ");
    }
    /*自分用ここまで*/
}
