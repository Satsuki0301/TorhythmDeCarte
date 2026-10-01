using DG.Tweening;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

//ディレイ
//seq?.Kill();
//seq = DOTween.Sequence();
//seq.AppendCallback(() => Debug.Log("手札の破棄"));
//seq.AppendCallback(() => handController.TurnEnd());
//seq.AppendInterval(10f);
//seq.AppendCallback(() => PlayerAttack());
//seq.AppendInterval(10f);
//seq.AppendCallback(() => EnemyAttack());
//seq.AppendInterval(10f);
//seq.AppendCallback(() => UseCardReset());
//seq.Play();

public class BattleContollre : MonoBehaviour
{
    private class DelayTask
    {
        public float delay;
        public Action action;

        public DelayTask(float delay, Action action)
        {
            this.delay = delay;
            this.action = action;
        }
    }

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

    //固定値
    private float baseSpacing = 3.0f;
    string STypeAll = "All";
    string STypeSingle = "Single";
    string STypeDouble = "Double";
    string ATypeATK = "ATK";
    string ATypeDEF = "DEF";
    private float delaySpan = 2f;
    private float delayDelta;
    private bool delayFlag = false;


    //テスト用
    private int drawInt;
    private Sequence seq;

    //メトロノームのスクリプト
    [SerializeField] private MetronomeSound metronomeSound;

    private void Awake()
    {
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ボタンのイベントリスナー
        turnButton.onClick.AddListener(TurnManagement);

        //敵を生成
        EnemyGenerate();
    }

// Update is called once per frame
    void Update()
    {
        if (delayFlag)
        {
            this.delayDelta += Time.deltaTime;
        }

        //敵がいないなら終了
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
            try
            {
                RunManager.Instance.InitializeRun();
                SceneManager.LoadScene("TitleScene");
            }
            catch
            {
            SceneManager.LoadScene("TitleScene");
            }

        }
    }

    /*呼び出し用(public)*/
    /*CardControllerが呼び出す関数*/
    //このターンに使ったカードの情報をリストに保存
    //使った全体攻撃カードを変数とリストに登録
    public void CardUse(int cost, int maxPower, int minPower, int level, string SType, string AType, GameObject enemyObj ,GameObject cardObj)
    {
        
        playerController.CostDecrease(cost);
        maxPowerCards.Add(maxPower);
        minPowerCards.Add(minPower);
        levelCards.Add(level);
        Stype.Add(SType);
        Atype.Add(AType);
        Debug.Log("ALLじゃない");
        Debug.Log(useCardCount);
        attackEnemyList[useCardCount, 0] = enemyObj;
        for(int i = 1; i < enemyObjList.Count; i++)
        {
            attackEnemyList[useCardCount, i] = null;
        }
        
        handController.MyListPosition(cardObj);
        useCardCount++;

    }

    //オーバーライド
    //使った全体攻撃カード以外の攻撃カードを変数とリストに登録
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
            Debug.Log(i);
            Debug.Log(useCardCount);
            attackEnemyList[useCardCount, i] = enemyObjList[i];
        }
        foreach(GameObject e in attackEnemyList)
        {
            Debug.Log(e);
        }
        handController.MyListPosition(cardObj);
        useCardCount++;

    }

    //使った防御カードを変数とリストに登録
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
    public bool CostChack(int cost)
    {
        if (playerController.CostChack() - cost < 0)
        {
            return false;
        }
        return true;
    }

    //プレイヤーの防御力を上げる
    //public void DefenseUp(int defense)
    //{
    //    playerController.DefenseUp(defense);
    //}

    public void MenuActive(int cost,int level, string SType)
    {
        textController.MenuSet(cost ,level, SType);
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

    public List<string> RhythmAtype()
    {
        return Atype;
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
        //メトロノームを停止する
        metronomeSound.StopMetronome();

        //サブカメラを消す
        rhythmCamera.SetActive(false);
        //メインカメラを表示
        battleCamera.SetActive(true);

        Back();
    }
    /*ここまでrhythmゲームが呼ぶ関数*/

    ///*playerControllerが呼び出す関数*/
    //public void SetRelic(string relicName, string relicEffect)
    //{
        
    //}

    /*呼び出し用ここまで*/

    /*自分用(private)*/
    //ターン終了のボタンが押された時
    private void TurnManagement()
    {
        Debug.Log("ターン終了");
        Debug.Log("自分の攻撃");
        Debug.Log(useCardCount);
        if(useCardCount > 0)
        {
            //このターンに使ったカードの攻撃力を合計して敵にダメージを与える
            RhythmCameraActive();
        }
        else
        {
            //カードの使用がないならリズムをとばす
            Back();
        }
       
    }

    //リズムゲームに画面変更
    private void RhythmCameraActive()
    {
        //メインカメラを消す
        battleCamera.SetActive(false);
        //サブカメラを表示
        rhythmCamera.SetActive(true);

        //メトロノームを開始
        metronomeSound.StartMetronome();
    }

    //戻るボタンが押されたとき
    private void Back()
    {
        handController.TurnEnd();
        PlayerAttack();
        seq?.Kill();
        seq = DOTween.Sequence();
        seq.AppendInterval(1f);
        seq.AppendCallback(() => EnemyAttack());
        seq.AppendInterval(1f);
        seq.AppendCallback(() => UseCardReset());

        seq.Play();

        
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
        //コストリセット
        playerController.CostReset();
        //防御リセット
        playerController.DefenseReset();
        delaySpan = 1f;

        drawInt = 4;
        deckController.TurnStartHand(drawInt);
    }

    //プレイヤーの攻撃または防御
    private void PlayerAttack()
    {
        Debug.Log("自分の攻撃");
        float power = 0;
        //使ったカードの枚数繰り返す
        for (int i = 0; i < useCardCount; i++)
        {
            //敵がいるか確認
            //いないならエラー
            if (enemyControllers.Count > 0)
            {
                //カードが攻撃タイプか防御タイプか確認して分岐
                //攻撃カードを使用
                if (Atype[i] == ATypeATK)
                {
                    //全体攻撃か二回攻撃か単体攻撃か確認して分岐
                    //全体攻撃
                    if (Stype[i] == STypeAll)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        power += minPowerCards[i];
                        Debug.Log(power);
                        int s = enemyObjList.Count;
                        for (int j = 0; j < s; j++)
                        {
                            EnemyController controller = attackEnemyList[i, j].GetComponent<EnemyController>();
                            controller.HpDecrease((int)power);
                        }

                    }
                    //二回攻撃
                    else if (Stype[i] == STypeDouble)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        power += minPowerCards[i];

                        for (int j = 0; j < 2; j++)
                        {
                            Debug.Log(power);
                            EnemyController controller = attackEnemyList[i, 0].GetComponent<EnemyController>();
                            controller.HpDecrease((int)power);
                        }
                    }
                    //単体攻撃
                    else if (Stype[i] == STypeSingle)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        power += minPowerCards[i];
                        Debug.Log(power);
                        EnemyController controller = attackEnemyList[i, 0].GetComponent<EnemyController>();
                        controller.HpDecrease((int)power);
                    }
                    //エラー確認
                    else
                    {
                        Debug.Log("エラー");
                    }
                }
                //防御カードを使用
                else if (Atype[i] == ATypeDEF)
                {
                    //全体防御
                    if (Stype[i] == STypeAll)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        power += minPowerCards[i];
                        Debug.Log(power);
                        int s = enemyObjList.Count;
                        for (int j = 0; j < s; j++)
                        {
                            playerController.DefenseUp((int)power);
                        }

                    }
                    //二回防御
                    else if (Stype[i] == STypeDouble)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        power += minPowerCards[i];

                        for (int j = 0; j < 2; j++)
                        {
                            Debug.Log(power);
                            playerController.DefenseUp((int)power);
                        }
                    }
                    //単体防御
                    else if (Stype[i] == STypeSingle)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        power += minPowerCards[i];
                        Debug.Log(power);
                        playerController.DefenseUp((int)power);
                    }
                    //エラー確認
                    else
                    {
                        Debug.Log("エラー");
                    }
                }
                //エラー確認
                else
                {
                    Debug.Log("エラー");
                }
                
                
            }
            //エラー確認
            else
            {
                Debug.Log("エラー");
                //EnemyGenerate();
            }
        }
        
    }
    /*自分用ここまで*/

    //テスト用
    private void EnemyAttack()
    {
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        if (enemyControllers.Count <= 0)
        {
            //EnemyGenerate();
            GameEnd();
        }
        else
        {
            Debug.Log(enemyControllers.Count);

            foreach (EnemyController controller in enemyControllers)
            {
                controller.BehaviorPattern();
            }
        }
    }
    /*テスト用はここまで*/
}
