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
    /*[SerializeField]*/ private Takahito_PlayerController playerController;
    //敵のHPバー
    [SerializeField] private Slider enemyHpUI;
    [SerializeField] private TextMeshProUGUI enemyHpText;

    [SerializeField] private Enemy enemyData;

    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite[] spriteList = new Sprite[2];

    //敵のステータス
    private int enemyMaxHp = 70; //HPバーに必要な最大値
    private int enemyHp = 70; //HP
    private int enemyAttack = 5; //攻撃力
    [SerializeField] private string spriteName; //画像


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        //statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    void Update()
    {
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
    //プレイヤーコントローラーの宣言
    public void StartSet(Takahito_PlayerController playerController)
    {
        this.playerController = playerController;
    }

    //敵の攻撃
    public void Attack()
    {
        //プレイヤーの防御力が0以下のときはHPを減らす
        if (playerController.DefenseChack() <= 0)
        {
            playerController.HpDecrease(enemyAttack);
        }
        else
        {
            playerController.DefenseDecrease(enemyAttack);
        }
        
    }

    //プレイヤーからの攻撃でHpを減少
    public void HpDecrease(int damage)
    {
        enemyHp -= damage;
        EnemyHp(enemyHp);
        //HPが0以下のときは敵を削除
        if (enemyHp <= 0)
        {
            Destroy(this.gameObject);
        }
    }
    /*呼び出し用ここまで*/


    /*自分用*/

    private void SetStart()
    {
        int s = Random.Range(0, 2);
        enemyMaxHp = enemyData.dataArray[s].Hp;
        enemyHp = enemyData.dataArray[s].Hp;
        enemyAttack = enemyData.dataArray[s].Attack;
        spriteName = enemyData.dataArray[s].Image;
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

    private Sprite SetSprite(string spriteName)
    {
        switch (spriteName)
        {
            case "Gslime":
                return spriteList[0];
            case "Bslime":
                return spriteList[1];
            default:
                Debug.Log(spriteName);
                return null;
        }
    }
    /*自分用ここまで*/
}
