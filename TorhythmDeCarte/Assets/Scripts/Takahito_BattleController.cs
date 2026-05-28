using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Takahito_BattleContolre : MonoBehaviour
{
    /*
     * やること
     * ターンの判定
     * HPの増減
     * 
     */

    //ほかのスクリプト呼び出し
    private Takahito_DeckController deckController;
    private Takahito_HandController handController;
    private Takahito_EnemyController enemyController;
    private Takahito_PlayerController playerController;

    [SerializeField] private GameObject mainCamera;
    [SerializeField] private GameObject subCamera;
    

    //ターン終了ボタン
    [SerializeField] Button turnButton;
    [SerializeField] Button deckLogButton;
    [SerializeField] Button backButton;


    //テスト用
    private int drawInt; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnButton.onClick.AddListener(turnManagement);
        deckLogButton.onClick.AddListener(deckLogList);
        backButton.onClick.AddListener(back);
        deckController = GameObject.Find("Deck").GetComponent<Takahito_DeckController>();
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        enemyController = GameObject.Find("Enemy").GetComponent<Takahito_EnemyController>();
        playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        //DeckController = GetComponent<Takahito_DeckController>();

    }

    // Update is called once per frame
    void Update()
    {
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
        Debug.Log("相手の攻撃");
        //相手の攻撃テスト
        enemyController.Attack();
        drawInt = 4;
        deckController.TurnStartHand(drawInt);
        
        
    }

    //デッキログのボタンが押されたとき
    private void deckLogList()
    {
        mainCamera.SetActive(false);
        subCamera.SetActive(true);
    }

    //戻るボタンが押されたとき
    private void back()
    {
        mainCamera.SetActive(true);
        subCamera.SetActive(false);
    }

    private void costUpdate(int useCost)
    {

    }

    /*自分用ここまで*/
}
