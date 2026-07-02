using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class Takahito_BattleContollre : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private Takahito_DeckController deckController;
    [SerializeField] private Takahito_HandController handController;
    [SerializeField] private Takahito_EnemyController enemyController;
    [SerializeField] private Takahito_PlayerController playerController;

    //カメラ
    [SerializeField] private GameObject mainCamera;
    //[SerializeField] private GameObject subCamera;


    //ターン終了ボタン
    [SerializeField] private Button turnButton;
    [SerializeField] private Button deckLogButton;
    //[SerializeField] private Button backButton;

    [SerializeField] private GameObject enemyObj;
    [SerializeField] private GameObject enemyArea;

    private List<int> maxPowerCards = new List<int>();
    private List<int> minPowerCards = new List<int>();
    private List<int> levelCards = new List<int>();
    private int useCardCount = 0;


    //テスト用
    private int drawInt; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ボタンのイベントリスナー
        turnButton.onClick.AddListener(TurnManagement);
        //今はない
        //deckLogButton.onClick.AddListener(DeckLogList);
        //backButton.onClick.AddListener(Back);

        //敵を生成
        EnemyGenerate();

        //deckController.testStart(enemyController);

        //他スクリプトの宣言
        //deckController = GameObject.Find("Deck").GetComponent<Takahito_DeckController>();
        //handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        //enemyController = GameObject.Find("Enemy").GetComponent<Takahito_EnemyController>();
        //playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();

    }

    // Update is called once per frame
    void Update()
    {
        //敵がいないなら終了
        if(enemyController == null)
        {
            EnemyGenerate();
            //SceneManager.LoadScene("TitleScene");
        }
        //テスト
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            deckController.TurnStartHand(1);
            //handController.CallArrangeCards();
        }
        if(playerController.HpChack() <= 0)
        {
            SceneManager.LoadScene("TitleScene");
        }
    }

    /*呼び出し用(public)*/
    //このターンに使ったカードの情報をリストに保存
    public void CardUse(int cost, int maxPower, int minPower, int level, GameObject cardObj)
    {
        playerController.CostDecrease(cost);
        maxPowerCards.Add(maxPower);
        minPowerCards.Add(minPower);
        levelCards.Add(level);
        handController.MyListPosition(cardObj);
        useCardCount++;
    }

    //敵の攻撃
    public void EnemyAttack(int enemyAttack)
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

    //ゴールドの獲得
    public void GoldGet(int gold)
    {
        playerController.GetGold(gold);
    }

    //コストが足りているかの確認
    public bool CostChack()
    {
        if (playerController.CostChack() <= 0)
        {
            return false;
        }
        return true;
    }

    /*呼び出し用ここまで*/

    /*自分用(private)*/
    //ターン終了のボタンが押された時
    private void TurnManagement()
    {
        Debug.Log("ターン終了");
        Debug.Log("自分の攻撃");
        //このターンに使ったカードの攻撃力を合計して敵にダメージを与える
        PlayerAttack(useCardCount);
        Debug.Log("手札の破棄");
        //手札破棄
        handController.TurnEnd();
        //コストリセット
        playerController.CostReset();
        //防御リセット
        playerController.DefenseReset();
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        if(enemyController != null)
        {
            enemyController.Attack();
        }
        drawInt = 4;
        deckController.TurnStartHand(drawInt);

        UseCardReset();
        
        
    }

    //後で実装
    //デッキログのボタンが押されたとき
    //private void DeckLogList()
    //{
    //    //メインカメラを消す
    //    mainCamera.SetActive(false);
    //    //サブカメラを表示
    //    subCamera.SetActive(true);
    //}

    ////戻るボタンが押されたとき
    //private void Back()
    //{
    //    //メインカメラを表示
    //    mainCamera.SetActive(true);
    //    //サブカメラを消す
    //    subCamera.SetActive(false);
    //}

    //敵の生成
    private void EnemyGenerate()
    {
        GameObject enemy = Instantiate(enemyObj, enemyArea.transform.position, Quaternion.identity, enemyArea.transform);
        enemyController = enemy.GetComponent<Takahito_EnemyController>();
        enemyController.StartSet(this);
    }

    //このターンに使ったカードの情報をリセット
    private void UseCardReset()
    {
        maxPowerCards.Clear();
        minPowerCards.Clear();
        levelCards.Clear();
        useCardCount = 0;
        Debug.Log(maxPowerCards.Count);
    }

    //プレイヤーの攻撃
    private void PlayerAttack(int useCardCount)
    {
        int power = 0;
        for (int i = 0; i < useCardCount; i++)
        {
            power += maxPowerCards[i];
        }
        enemyController.HpDecrease(power);
    }
    /*自分用ここまで*/

    //テスト用
    /*テスト用はここまで*/
}
