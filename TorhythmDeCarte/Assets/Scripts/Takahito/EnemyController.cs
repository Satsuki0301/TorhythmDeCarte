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

    //敵のエクセルデータ
    [SerializeField] private Enemy enemyData;

    //敵の画像
    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite[] spriteList = new Sprite[2];
    private List<EnemySpriteList> enemySpriteList = new List<EnemySpriteList>();

    //敵のステータス
    private int enemyMaxHp; //HPバーに必要な最大値
    private int enemyHp; //HP
    private int enemyAttack; //攻撃力
    private int enemyDefense;
    [SerializeField] private string spriteName; //画像
    private int attackPatterns = 0;
    private List<String> attackPatternList = new List<string>();
    private List<int> behaviorPatternrateList = new List<int>();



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
        //テスト
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            my.sprite = spriteList[1];
        }
    }

    void Awake()
    {
        //敵ステータスの初期化
        SetStart();
        //HPバーの設定
        enemyHpUI.maxValue = enemyMaxHp;
        enemyHpUI.value = enemyHp;
        enemyHpText.text = enemyHp.ToString();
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
        int s = Random.Range(0, 2);
        //this.enemyMaxHp = enemyData.dataArray[s].Hp;
        this.enemyMaxHp = enemyData.dataArray[s].Hp * 10;
        //this.enemyHp = enemyData.dataArray[s].Hp;
        this.enemyHp = enemyData.dataArray[s].Hp * 10;
        this.enemyAttack = enemyData.dataArray[s].Attack;
        this.enemyDefense = enemyData.dataArray[s].Debuff;
        this.spriteName = enemyData.dataArray[s].Image;
        this.attackPatterns = enemyData.dataArray[s].Attackpatterns;

        for (int i = 1; i <= attackPatterns; i++)
        {
            attackPatternList.Add((string)enemyData.dataArray[0].GetType().
                GetProperty($"Attackpattern{i}").GetValue(enemyData.dataArray[s]));
            behaviorPatternrateList.Add((int)enemyData.dataArray[0].GetType().
                GetProperty($"Attackpatternrate{i}").GetValue(enemyData.dataArray[s]));
        }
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
            case "slime 1":
                return spriteList[0];
            case "slime 2":
                return spriteList[1];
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
