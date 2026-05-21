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

    //ターン終了ボタン
    [SerializeField] Button turnButton;

    //テスト用
    private int drawInt; 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnButton.onClick.AddListener(turnManagement);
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

    private void costUpdate(int useCost)
    {

    }


}
