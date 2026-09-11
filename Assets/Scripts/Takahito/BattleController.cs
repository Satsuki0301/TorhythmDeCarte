using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;
using Random = UnityEngine.Random;

public class BattleContollre : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private DeckController deckController;
    [SerializeField] private HandController handController;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private ChangeCard changeCardController;
    [SerializeField] private RelicController relicController;
    [SerializeField] private TextController textController;

    //カメラ
    [SerializeField] private GameObject battleCamera;
    [SerializeField] private GameObject rhythmCamera;

    //ターン終了ボタン
    [SerializeField] private Button turnButton;
    [SerializeField] private Button deckLogButton;
    //[SerializeField] private Button backButton;

    //敵の生成に必要な変数
    [SerializeField] private GameObject enemyObj;
    [SerializeField] private GameObject enemyArea;
    [SerializeField] private GameObject enemyAreaMax;
    [SerializeField] private GameObject enemyAreaMin;

    private GameObject[,] attackEnemyList;  

    //rhythmゲームに渡す変数
    private List<int> maxPowerCards = new List<int>();
    private List<int> minPowerCards = new List<int>();
    private List<int> levelCards = new List<int>();
    [SerializeField]private int useCardCount = 0;

    //rhythmゲームからもらう変数
    private List<int> attackList = new List<int>();

    //カードタイプ
    private List<string> Stype = new List<string>();
    private List<string> Atype = new List<string>();

    private List<GameObject> enemyObjList = new List<GameObject>();
    private List<EnemyController> enemyControllers = new List<EnemyController>();
    private float baseSpacing = 3.0f;
    string STypeAll = "All";
    string STypeSingle = "Single";
    string STypeDouble = "Double";
    string ATypeATK = "ATK";
    string ATypeDEF = "DEF";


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
        //EnemyGenerate();
        //}
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            for(int i = 0; i < useCardCount; i++)
            {
                attackList.Add(50);
            }
            Back();
        }
        if (playerController.HpChack() <= 0)
        {
            RunManager.Instance.InitializeRun();
            SceneManager.LoadScene("TitleScene");
        }
    }

    /*呼び出し用(public)*/
    /*CardControllerが呼び出す関数*/
    //このターンに使ったカードの情報をリストに保存
    public void CardUse(int cost, int maxPower, int minPower, int level, string SType, string AType, GameObject enemyObj ,GameObject cardObj)
    {
        
        playerController.CostDecrease(cost);
        maxPowerCards.Add(maxPower);
        minPowerCards.Add(minPower);
        levelCards.Add(level);
        Stype.Add(SType);
        Atype.Add(AType);
        Debug.Log("ALLじゃない");
        attackEnemyList[useCardCount, 0] = enemyObj;
        for(int i = 1; i < enemyObjList.Count; i++)
        {
            attackEnemyList[useCardCount, i] = null;
        }
        
        handController.MyListPosition(cardObj);
        useCardCount++;

    }

    //オーバーライド
    public void CardUse(int cost, int maxPower, int minPower, int level, string SType, string AType, GameObject cardObj)
    {
        
        playerController.CostDecrease(cost);
        maxPowerCards.Add(maxPower);
        minPowerCards.Add(minPower);
        levelCards.Add(level);
        Stype.Add(SType);
        Atype.Add(AType);
        for (int i = 0; i < enemyObjList.Count; i++)
        {
            attackEnemyList[useCardCount, i] = enemyObjList[i];
        }
        foreach(GameObject e in attackEnemyList)
        {
            Debug.Log(e);
        }
        handController.MyListPosition(cardObj);
        useCardCount++;

    }

    public void BuffCardUse(int cost, int maxPower, int minPower, int level, string SType, string AType, GameObject cardObj)
    {

        playerController.CostDecrease(cost);
        maxPowerCards.Add(maxPower);
        minPowerCards.Add(minPower);
        levelCards.Add(level);
        Stype.Add(SType);
        Atype.Add(AType);
        handController.MyListPosition(cardObj);
        useCardCount++;

    }

    //カードタイプの変換
    public bool IsChangeCard()
    {
        return changeCardController.IsChangeCard();
    }

    public void BackChangeCard()
    {
        changeCardController.BackChangeCard();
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

    public void MenuActive(int level, string SType)
    {
        textController.MenuSet(level, SType);
    }

    public void MenuActive(string effect)
    {
        textController.MenuSet(effect);
    }

    public void MenuActive()
    {
        textController.MenuSet();
    }
    /*CardControllerが呼び出す関数ここまで*/

    /*EnemyControllerが呼び出す関数*/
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


    //敵が倒された時の削除処理
    public void EnemyDie(EnemyController enemy)
    {
        enemyObjList.Remove(enemy.gameObject);
        //enemyController = null;
        enemyControllers.Remove(enemy);
    }

    //ゴールドの獲得
    public void GoldGet(int gold)
    {
        playerController.GetGold(gold);
    }

    public void RelicDrop(int num)
    {
        playerController.GetRelic(num);
    }
    /*EnemyControllerが呼び出す関数ここまで*/

    /*rhythmゲームが呼ぶ関数*/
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

    //rhythmゲームの成功率をリストで受け取る
    public void GetList(List<int> getAttackList)
    {
        attackList = getAttackList;
        for(int i = 0; i < attackList.Count; i++)
        {
            Debug.Log(attackList[i]);
        }
    }
    
    //リズムゲームが終わったらカメラをバトルに戻す
    public void BattleCameraActive()
    {
        //サブカメラを消す
        rhythmCamera.SetActive(false);
        //メインカメラを表示
        battleCamera.SetActive(true);

        Back();
    }
    /*ここまでrhythmゲームが呼ぶ関数*/

    /*playerControllerが呼び出す関数*/
    public void SetRelic(string relicName, string relicEffect)
    {
        
    }

    /*呼び出し用ここまで*/

    /*自分用(private)*/
    //ターン終了のボタンが押された時
    private void TurnManagement()
    {
        Debug.Log("ターン終了");
        Debug.Log("自分の攻撃");
        if(useCardCount > 0)
        {
            //このターンに使ったカードの攻撃力を合計して敵にダメージを与える
            RhythmCameraActive();
        }
        //カードの使用がないならリズムをとばす
        Back();
    }

    //後で実装
    //デッキログのボタンが押されたとき
    //private void DeckLogList()
    //{
    //}

    //戻るボタンが押されたとき
    private void Back()
    {

        PlayerAttack(useCardCount);
        Debug.Log("手札の破棄");
        //手札破棄
        handController.TurnEnd();
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        if (enemyControllers.Count <= 0)
        {
            //EnemyGenerate();
            GameEnd();
        }
        else
        {

            foreach (EnemyController controller in enemyControllers)
            {
                controller.BehaviorPattern();
            }
        }
        //コストリセット
        playerController.CostReset();
        //防御リセット
        playerController.DefenseReset();
        drawInt = 4;
        deckController.TurnStartHand(drawInt);

        UseCardReset();
    }

    private void RhythmCameraActive()
    {
        //メインカメラを消す
        battleCamera.SetActive(false);
        //サブカメラを表示
        rhythmCamera.SetActive(true);
    }


    private void GameEnd()
    {
        SceneManager.LoadScene("MapScene");
    }

    //敵の生成
    private void EnemyGenerate()
    {
        //敵の数をランダムで設定
        int s = Random.Range(1,4);
        //int s = 3;
        //敵の数にお応じて配列の数変動
        attackEnemyList = new GameObject[8, s];

        //敵の数だけ繰り返す
        for (int i = 1; i <= s; i++)
        {
            //生成位置を敵の数で変動
            Vector3 pos = new Vector3(
                (enemyAreaMax.transform.position.x - enemyAreaMin.transform.position.x) / (s + 1) * i + enemyAreaMin.transform.position.x
                , enemyArea.transform.position.y
                , 0);
            //生成
            GameObject enemy = Instantiate(enemyObj, pos, Quaternion.identity, enemyArea.transform);
            enemyObjList.Add(enemy);
            //enemycontrollerをリストに追加とbattleControllerを設定
            EnemyController controller = enemy.GetComponent<EnemyController>();
            enemyControllers.Add(controller);
            controller.StartSet(this);
            //敵のCanvasの位置を設定
            controller.SetCanvasPosition((i - 1) * 30f);

        }
    }

    //このターンに使ったカードの情報をリセット
    private void UseCardReset()
    {
        maxPowerCards.Clear();
        minPowerCards.Clear();
        levelCards.Clear();
        Stype.Clear();
        Atype.Clear();
        useCardCount = 0;
    }

    //プレイヤーの攻撃
    private void PlayerAttack(int useCardCount)
    {
        float power = 0;
        for (int i = 0; i < useCardCount; i++)
        {
            if (enemyControllers.Count > 0)
            {
                if (Atype[i] == ATypeATK)
                {
                    if (Stype[i] == STypeAll)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100);
                        power += minPowerCards[i];
                        Debug.Log(power);
                        int s = enemyObjList.Count;
                        for (int j = 0; j < s; j++)
                        {
                            EnemyController controller = attackEnemyList[i, j].GetComponent<EnemyController>();
                            controller.HpDecrease((int)power);
                        }

                    }
                    else if (Stype[i] == STypeDouble)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100);
                        power += minPowerCards[i];

                        for (int j = 0; j < 2; j++)
                        {
                            Debug.Log(power);
                            EnemyController controller = attackEnemyList[i, 0].GetComponent<EnemyController>();
                            controller.HpDecrease((int)power);
                        }
                    }
                    else if (Stype[i] == STypeSingle)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100);
                        power += minPowerCards[i];
                        Debug.Log(power);
                        EnemyController controller = attackEnemyList[i, 0].GetComponent<EnemyController>();
                        controller.HpDecrease((int)power);
                    }
                    else
                    {
                        Debug.Log("エラー");
                    }
                }
                else if (Atype[i] == ATypeDEF)
                {

                }
                else
                {
                    Debug.Log("エラー");
                }
                
                
            }
            else
            {
                //EnemyGenerate();
            }
        }
        
    }
    /*自分用ここまで*/

    //テスト用
    /*テスト用はここまで*/
}
