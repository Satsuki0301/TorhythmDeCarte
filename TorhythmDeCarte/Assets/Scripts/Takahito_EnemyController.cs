using NUnit.Framework.Internal;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class Takahito_EnemyController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    [SerializeField] private Takahito_PlayerController playerController;
    //敵のHPバー
    [SerializeField] private Slider enemyHpUI;

    [SerializeField] private Enemy enemyData;

    [SerializeField] private SpriteRenderer my;
    [SerializeField] private Sprite sprite1;
    [SerializeField]private string spritename = "\"C:\\Users\\2411095\\Documents\\TorhythmDeCarte\\TorhythmDeCarte\\Assets\\EnemyImage\\slime\\slime 1.png\"";

    //敵のステータス
    private int enemyMaxHp = 70; //HPバーに必要な最大値
    private int enemyHp = 70; //HP
    private int enemyAttack = 5; //攻撃力


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //HPバーのマックス値の設定
        enemyHpUI.maxValue = enemyMaxHp;
        enemyHpUI.value = enemyHp;
        //playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        //statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            my.sprite = Resources.Load<Sprite>("Sprites/" + spritename);
            Debug.Log(sprite1);
        }
    }


    /*呼び出し用(public)*/
    //敵の攻撃
    public void Attack()
    {
        //プレイヤーの防御力が0以下のときはHPを減らす
        if (playerController.defenseChack() <= 0)
        {
            playerController.HpDecrease(enemyAttack);
        }
        else
        {
            playerController.defenseDecrease(enemyAttack);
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

    //敵のHPの更新
    private void EnemyHp(int enemyHp)
    {
        //HPの変数の更新
        this.enemyHp = enemyHp;
        enemyHpUI.value = enemyHp;
    }
    /*自分用ここまで*/
}
