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

    //rhythmゲームに渡す変数
    private List<int> maxPowerCards = new List<int>();
    private List<int> minPowerCards = new List<int>();
    private List<int> levelCards = new List<int>();
    [SerializeField]private int useCardCount = 0;

    //rhythmゲームからもらう変数
    private List<int> attackList = new List<int>();

    private List<GameObject> enemyObjList = new List<GameObject>();
    private List<EnemyController> enemyControllers = new List<EnemyController>();
    private float baseSpacing = 3.0f;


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

    public void MenuActive(int maxpower, int minpower)
    {
        textController.MenuSet(maxpower, minpower);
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

    //rhythmゲームが呼ぶ関数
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

    public void GetList(List<int> getAttackList)
    {
        attackList = getAttackList;
        for(int i = 0; i < attackList.Count; i++)
        {
            Debug.Log(attackList[i]);
        }
    }

    public void BattleCameraActive()
    {
        //サブカメラを消す
        rhythmCamera.SetActive(false);
        //メインカメラを表示
        battleCamera.SetActive(true);

        Back();
    }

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
        //このターンに使ったカードの攻撃力を合計して敵にダメージを与える
        RhythmCameraActive();
        
        
        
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
            EnemyGenerate();
            //GameEnd();
        }
        else
        {
            for (int i = 0; i < enemyControllers.Count; i++)
            {
                enemyControllers[i].BehaviorPattern();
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
        //int s = Random.Range(1,4);
        int s = 1;

        float spacing = Mathf.Max(0.5f, baseSpacing - (s * 0.1f));

        for (int i = 0; i < s; i++)
        {
            Vector3 pos = new Vector3(i * spacing, enemyArea.transform.position.y, 0);
            Instantiate(enemyObj, pos, Quaternion.identity, enemyArea.transform);
        }
            //if(s == 1)
            //{
            //    GameObject enemy = Instantiate(enemyObj, enemyArea.transform.position, Quaternion.identity, enemyArea.transform);
            //    enemyControllers.Add(enemy.GetComponent<EnemyController>());
            //    enemyControllers[enemyControllers.Count - 1].StartSet(this);
            //    enemyObjList.Add(enemy);
            //    Debug.Log("敵が死んだので生成");
            //}else if(s == 2)
            //{
            //    for (int i = 0; i < s; i++)
            //    {
            //        GameObject enemy = Instantiate(enemyObj, enemyArea.transform.position, Quaternion.identity, enemyArea.transform);
            //        enemyControllers.Add(enemy.GetComponent<EnemyController>());
            //        enemyControllers[enemyControllers.Count - 1].StartSet(this);
            //        enemyObjList.Add(enemy);
            //        enemyObjList[i].transform.localPosition = new Vector3(-3f + 3 * i, 0f, 0.0f);
            //        Debug.Log("敵が死んだので生成");
            //    }

            //}else if(s == 3)
            //{
            //    for (int i = 0; i < s; i++)
            //    {
            //        GameObject enemy = Instantiate(enemyObj, enemyArea.transform.position, Quaternion.identity, enemyArea.transform);
            //        enemyControllers.Add(enemy.GetComponent<EnemyController>());
            //        enemyControllers[enemyControllers.Count - 1].StartSet(this);
            //        enemyObjList.Add(enemy);
            //        enemyObjList[i].transform.localPosition = new Vector3(-6f + 3 * i, 0f, 0.0f);
            //        Debug.Log("敵が死んだので生成");
            //    }
            //}
            //else
            //{
            //    Debug.Log("エラー");
            //}

        }

    //このターンに使ったカードの情報をリセット
    private void UseCardReset()
    {
        maxPowerCards.Clear();
        minPowerCards.Clear();
        levelCards.Clear();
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
                power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                power = MathF.Round(power / 100);
                power += minPowerCards[i];
                Debug.Log(power);
                enemyControllers[enemyControllers.Count - 1].HpDecrease((int)power);
            }
            else
            {
                EnemyGenerate();
            }
        }
        
    }
    /*自分用ここまで*/

    //テスト用
    /*テスト用はここまで*/
}
