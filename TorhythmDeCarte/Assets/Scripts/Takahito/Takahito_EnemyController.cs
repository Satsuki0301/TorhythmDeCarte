using NUnit.Framework.Internal;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class Takahito_EnemyController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    private Takahito_BattleContollre battleContollre;
    //敵のHPバー
    [SerializeField] private Slider enemyHpUI;
    [SerializeField] private TextMeshProUGUI enemyHpText;

    //敵のエクセルデータ
    [SerializeField] private Enemy enemyData;

    //敵の画像
    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite[] spriteList = new Sprite[2];

    //敵のステータス
    private int enemyMaxHp; //HPバーに必要な最大値
    private int enemyHp; //HP
    private int enemyAttack; //攻撃力
    [SerializeField] private string spriteName; //画像


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log(enemyHp);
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
    public void StartSet(Takahito_BattleContollre battleContollre)
    {
        this.battleContollre = battleContollre;
    }

    //敵の攻撃
    public void Attack()
    {
        battleContollre.EnemyAttack(enemyAttack);
    }

    //プレイヤーからの攻撃でHpを減少
    public void HpDecrease(int damage)
    {
        Debug.Log(enemyHp);
        this.enemyHp -= damage;
        Debug.Log(enemyHp);
        EnemyHp(enemyHp);
        //HPが0以下のときは敵を削除
        if (enemyHp <= 0)
        {
            GoldDrop();
            Destroy(this.gameObject);
        }
    }
    /*呼び出し用ここまで*/


    /*自分用*/
    //敵ステータスの初期化
    private void SetStart()
    {
        int s = Random.Range(0, 2);
        this.enemyMaxHp = enemyData.dataArray[s].Hp;
        this.enemyHp = enemyData.dataArray[s].Hp;
        Debug.Log(enemyHp);
        this.enemyAttack = enemyData.dataArray[s].Attack;
        this.spriteName = enemyData.dataArray[s].Image;
        Debug.Log(enemyData.dataArray[s].Enemyid);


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
        //Debug.Log(playerController);
        battleContollre.GoldGet(i);
    }
    /*自分用ここまで*/
}
