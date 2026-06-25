using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class Takahito_BattleContolre : MonoBehaviour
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


    //テスト用
    private int drawInt; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ボタンのイベントリスナー
        turnButton.onClick.AddListener(turnManagement);
        //今はない
        //deckLogButton.onClick.AddListener(deckLogList);
        //backButton.onClick.AddListener(back);

        //敵を生成
        //enemyGenerate();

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
            SceneManager.LoadScene("TitleScene");
        }
        //テスト
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            deckController.TurnStartHand(1);
            //handController.CallArrangeCards();
        }
        if(playerController.hpChack() <= 0)
        {
            SceneManager.LoadScene("TitleScene");
        }
    }

    public Takahito_EnemyController test()
    {
        return enemyController;
    }

    public Takahito_PlayerController test2()
    {
        return playerController;
    }

    /*自分用(private)*/
    //ターン終了のボタンが押された時
    private void turnManagement()
    {
        Debug.Log("ターン終了");
        Debug.Log("自分の攻撃");
        Debug.Log("手札の破棄");
        //手札破棄
        handController.TurnEnd();
        //コストリセット
        playerController.costReset();
        playerController.defenseReset();
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        if(enemyController != null)
        {
            enemyController.Attack();
        }
        drawInt = 4;
        deckController.TurnStartHand(drawInt);
        
        
    }

    //後で実装
    //デッキログのボタンが押されたとき
    //private void deckLogList()
    //{
    //    //メインカメラを消す
    //    mainCamera.SetActive(false);
    //    //サブカメラを表示
    //    subCamera.SetActive(true);
    //}

    ////戻るボタンが押されたとき
    //private void back()
    //{
    //    //メインカメラを表示
    //    mainCamera.SetActive(true);
    //    //サブカメラを消す
    //    subCamera.SetActive(false);
    //}

    //敵の生成
    //private void enemyGenerate()
    //{
    //    GameObject enemy = Instantiate(enemyObj, enemyArea.transform.position, Quaternion.identity, enemyArea.transform);
    //    enemyController = enemy.GetComponent<Takahito_EnemyController>();
    //    enemyController.StartSet(playerController);
    //}
    /*自分用ここまで*/
}
