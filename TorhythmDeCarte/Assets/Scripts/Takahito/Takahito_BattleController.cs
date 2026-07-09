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
    [SerializeField] private Takahito_ChangeCard changeCardController;

    //カメラ
    [SerializeField] private GameObject battleCamera;
    [SerializeField] private GameObject rhythmCamera;


    //ターン終了ボタン
    [SerializeField] private Button turnButton;
    [SerializeField] private Button deckLogButton;
    //[SerializeField] private Button backButton;

    [SerializeField] private GameObject enemyObj;
    [SerializeField] private GameObject enemyArea;

    private List<int> maxPowerCards = new List<int>();
    private List<int> minPowerCards = new List<int>();
    private List<int> levelCards = new List<int>();
    [SerializeField]private int useCardCount = 0;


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

    }

    // Update is called once per frame
    void Update()
    {
        //敵がいないなら終了
        //if (enemyController == null)
        //{
        //    //EnemyGenerate();
        //    //SceneManager.LoadScene("TitleScene");
        //}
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
    /*CardControllerが呼び出す関数*/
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

    //カードタイプの変換
    public bool IsChangeCard()
    {
        return changeCardController.IsChangeCard();
    }

    //手札整理の呼び出し
    public void CollArrangeCards()
    {
        handController.CallArrangeCards();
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

    //プレイヤーの防御力を上げる
    public void DefenseUp(int defense)
    {
        playerController.DefenseUp(defense);
    }
    /*CardControllerが呼び出す関数ここまで*/

    /*EnemyControllerが呼び出す関数*/
    //敵の攻撃
    public void EnemyAttack(int enemyAttack)
    {
        Debug.Log(playerController.DefenseChack());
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

    public void EnemyDie()
    {
        enemyController = null;
    }

    //ゴールドの獲得
    public void GoldGet(int gold)
    {
        playerController.GetGold(gold);
    }
    /*EnemyControllerが呼び出す関数ここまで*/

    public List<int> RhythmMaxPower()
    {
        return maxPowerCards;
    }

    public List<int> RhythmMinPower()
    {
        return minPowerCards;
    }

    public List<int> RhythmLevel()
    {
        return levelCards;
    }

    public int RhythmUseCard()
    {
        return useCardCount;
    }

    /*呼び出し用ここまで*/

    /*自分用(private)*/
    //ターン終了のボタンが押された時
    private void TurnManagement()
    {
        Debug.Log("ターン終了");
        Debug.Log("自分の攻撃");
        //このターンに使ったカードの攻撃力を合計して敵にダメージを与える
        test();
        PlayerAttack(useCardCount);
        Debug.Log("手札の破棄");
        //手札破棄
        handController.TurnEnd();
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        if (enemyController == null)
        {
            EnemyGenerate();
        }
        else
        {
            enemyController.Attack();
        }
        //コストリセット
        playerController.CostReset();
        //防御リセット
        playerController.DefenseReset();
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

    private void test()
    {
        //メインカメラを消す
        battleCamera.SetActive(false);
        //サブカメラを表示
        rhythmCamera.SetActive(true);
    }

    //敵の生成
    private void EnemyGenerate()
    {
        GameObject enemy = Instantiate(enemyObj, enemyArea.transform.position, Quaternion.identity, enemyArea.transform);
        enemyController = enemy.GetComponent<Takahito_EnemyController>();
        enemyController.StartSet(this);
        Debug.Log("敵が死んだので生成");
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
