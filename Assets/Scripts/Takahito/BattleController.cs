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

    //手札の初期値
    private int drawInt;
    //遅延に関する
    private Sequence seq;

    //メトロノームのスクリプト
    [SerializeField] private MetronomeSound metronomeSound;

    //固定値
    //カードのタイプに関する
    private string STypeAll = "All";
    private string STypeSingle = "Single";
    private string STypeDouble = "Double";
    private string ATypeATK = "ATK";
    private string ATypeDEF = "DEF";
    //シーンに関する
    private string battleSceneName = "BattleScene";
    private string bossSceneName = "BossScene";
    //バトルに出てくる敵の数に関する
    private int minEnemyInt = 1;
    private int maxEnemyInt = 4;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ボタンのイベントリスナー
        turnButton.onClick.AddListener(TurnManagement);

        //敵を生成
        if(SceneManager.GetActiveScene().name == battleSceneName)
        {
            EnemyGenerate();
        }
        else　if(SceneManager.GetActiveScene().name == bossSceneName)
        {
            EnemyBossGenerate();
        }
            
    }

// Update is called once per frame
    void Update()
    {
        //敵がいないなら終了
        if (Keyboard.current.slashKey.wasPressedThisFrame)
        {
            for(int i = 0; i < useCardCount; i++)
            {
                attackList.Add(100);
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

    //敵の生成
    private void EnemyGenerate()
    {
        //敵の数をランダムで設定
        int count = Random.Range(minEnemyInt,maxEnemyInt);
        //敵の数にお応じて配列の数変動
        attackEnemyList = new GameObject[8, count];

        //敵の数だけ繰り返す
        for (int i = 1; i <= count; i++)
        {
            //生成位置を敵の数で変動
            Vector3 pos = new Vector3(
                (enemyAreaMax.transform.position.x - enemyAreaMin.transform.position.x) / (count + 1) * i + enemyAreaMin.transform.position.x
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


    //敵の生成
    private void EnemyBossGenerate()
    {
        //敵の数
        int count = 1;
        //敵の数にお応じて配列の数変動
        attackEnemyList = new GameObject[8, count];

        //生成位置を敵の数で変動
        Vector3 pos = new Vector3(
            (enemyAreaMax.transform.position.x - enemyAreaMin.transform.position.x) / (count + 1) * count + enemyAreaMin.transform.position.x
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
        controller.SetCanvasPosition((count - 1) * 30f);
    }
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
        Debug.Log(enemyControllers.Count);
        if (enemyControllers.Count <= 0)
        {
            //seq?.Kill();
            //seq = DOTween.Sequence();
            //seq.AppendInterval(1f);
            //seq.AppendCallback(() => GameEnd());
            GameEnd();
        }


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
                            controller.HpDecrease((int)power + playerController.AttackUp());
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
                            controller.HpDecrease((int)power + playerController.AttackUp());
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
                        controller.HpDecrease((int)power + playerController.AttackUp());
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
                            playerController.GuardUp((int)power);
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
                            playerController.GuardUp((int)power);
                        }
                    }
                    //単体防御
                    else if (Stype[i] == STypeSingle)
                    {
                        power = (maxPowerCards[i] - minPowerCards[i]) * attackList[i];
                        power = MathF.Round(power / 100, MidpointRounding.AwayFromZero);
                        Debug.Log(power);
                        power += minPowerCards[i];
                        playerController.GuardUp((int)power);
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

    //敵の攻撃
    private void EnemyAttack()
    {
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        if (enemyControllers.Count <= 0)
        {
            GameEnd();
        }
        else
        {
            //敵の数だけ攻撃を回す
            foreach (EnemyController controller in enemyControllers)
            {
                controller.BehaviorPattern();
            }
        }
    }


    private void GameEnd()
    {
        SceneManager.LoadScene("MapScene");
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
        playerController.GuardReset();

        if (enemyControllers.Count <= 0) 
        {
            return;
        }
        drawInt = 4;
        deckController.TurnStartHand(drawInt);
    }
    /*自分用ここまで*/

    /*呼び出し用(public)*/
    /*CardControllerが呼び出す関数*/
    //カードの上にカーソルが乗ったらメニューにカードのレベルなどを表示
    public void MenuActive(int cost, int level, string SType)
    {
        textController.MenuSet(cost, level, SType);
    }

    //レリック用のメニュー表示
    public void MenuActive()
    {
        textController.MenuSet();
    }

    //カードの上からカーソルが外れたらメニューを消す
    public void MenuActive(string effect)
    {
        textController.MenuSet(effect);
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

    //このターンに使ったカードの情報をリストに保存
    //使った全体攻撃カードを変数とリストに登録
    public void CardUse(int cost, int maxPower, int minPower, int level, string SType, string AType, GameObject enemyObj, GameObject cardObj)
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
        for (int i = 1; i < enemyObjList.Count; i++)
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
        foreach (GameObject e in attackEnemyList)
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

    public void CostOverText()
    {
        textController.CostOverText();
    }

    //カードタイプの変換を行うモードのflagを返す
    public bool IsChangeCard()
    {
        return changeCardController.IsChangeCard();
    }
    /*CardControllerが呼び出す関数ここまで*/

    /*EnemyControllerが呼び出す関数*/
    //敵の攻撃
    public void EnemyAttack(int enemyAttack)
    {
        //プレイヤーの防御力が0以下のときはHPを減らす
        if (playerController.GuardChack() <= 0)
        {
            playerController.HpDecrease(enemyAttack);
        }
        else
        {
            playerController.GuardDecrease(enemyAttack);
        }
    }

    /*rhythmゲームが呼ぶ関数*/
    /*rhythmゲームに必要な変数*/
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
    /*ここまでrhythmゲームに必要な変数*/

    //rhythmゲームの成功率をリストで受け取る
    public void GetList(List<int> getAttackList)
    {
        attackList = getAttackList;
        for (int i = 0; i < attackList.Count; i++)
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

    //敵が倒された時の削除処理
    public void EnemyDie(EnemyController enemy)
    {
        //リストから倒された敵を削除
        enemyObjList.Remove(enemy.gameObject);
        enemyControllers.Remove(enemy);
    }

    //ゴールドの獲得
    public void GoldGet(int gold)
    {
        playerController.GetGold(gold);
    }
    /*EnemyControllerが呼び出す関数ここまで*/

    ///*playerControllerが呼び出す関数*/
    /*呼び出し用ここまで*/
}
