using System.Collections.Generic;
using UnityEngine;

public class Takahito_DeckController : MonoBehaviour
{
    /*
     * 決めたい
     * デッキの内容どこでもつ？
     * デッキの動作と宣言分けたい
    */

    //ほかのスクリプト呼び出し
    [SerializeField] private Takahito_EnemyController enemyController;
    [SerializeField] private Takahito_HandController handController;
    [SerializeField] private Takahito_PlayerController playerController;
    [SerializeField] private Takahito_BattleContollre battleController;

    //カードコントローラーの宣言
    private Takahito_CardController cardController;

    //保存用変数
    private GameObject drawCard;

    //オブジェクト
    [SerializeField] private GameObject cardObj;
    [SerializeField] private GameObject hand;

    //[SerializeField] private ExcelExample excelExample;
    [SerializeField] private Card cardDate;

    //スタートに必要な変数
    private int startHands = 4;
    private const float cardSize = 0.2f;
    private const int x = -5;
    private const int y = -4;
    //カードイラストのリスト
    [SerializeField] private Sprite[] sprite = new Sprite[3];

    //デッキログのリスト
    private List<CardData> deckList = new List<CardData>();
    private List<GameObject> deckLogList = new List<GameObject>();
    //private GameObject CardObj;
    //private GameObject prameter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 他スクリプトの宣言
        //handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        //Debug.Log(hand.transform);
        //CardObj = GameObject.Find("CardTest");
        //起動したらHandにカード生成
        //test();


        //Debug.Log(tempmaster.dataArray[1].Hp);
        //deckList.Add();
        for (int i = 0; i < startHands; i++)
        {
            //カード生成
            drawCard = Spawn(i);
            drawCard.transform.localScale = new Vector2(cardSize, cardSize);
            //HandControllerのListに追加
            AddCard(drawCard);
        }
        //手札整理
        Debug.Log("手札整理");
        Invoke("ArrangeCards", 0.05f);
    }

    // Update is called once per frame
    void Update()
    {
    }

    /*呼び出し用(public)*/
    //ターン開始時の手札配り
    public void TurnStartHand(int drawInt)
    {
        //Debug.Log("配る");
        for (int i = 0; i < drawInt; i++)
        {
            //カード生成
            drawCard = Spawn(i);
            drawCard.transform.localScale = new Vector2(cardSize, cardSize);
            //HandControllerのListに追加
            Debug.Log("手札整理");
            AddCard(drawCard);
        }

        //Debug.Log("手札整理");
        //手札整理
        Invoke("ArrangeCards", 0.05f);
    }

    //使ったカードのリスト追加
    public void DeckLogListAdd(GameObject deleteCard)
    {
        deckLogList.Add(deleteCard);
    }
    /*呼び出し用ここまで*/

    /*自分用(private)*/
    //カード生成
    private GameObject Spawn(int i)
    {
        GameObject card = Instantiate(cardObj, new Vector3(100, 0, 0), Quaternion.identity, hand.transform);
        //カードコントローラーに他スクリプトを渡す
        cardController = card.GetComponent<Takahito_CardController>();
        //cardController.StartSet(enemyController, handController, playerController);
        cardController.StartSet(battleController);
        //リストからランダムにカードイラストを選ぶ
        //SpriteRenderer s = card.GetComponent<SpriteRenderer>();
        //s.sprite = sprite[Random.Range(0, 3)];
        return card;
    }

    //HandControllerのListに追加の関数
    private void AddCard( GameObject cardObj)
    {
        handController.AddCards(cardObj);
        //cardObj.transform.SetAsLastSibling();
    }

    //手札整理の関数
    private void ArrangeCards()
    {
        handController.CallArrangeCards();
    }
    /*自分用ここまで*/

    //public void testStart(Takahito_EnemyController controller)
    //{
    //    enemyController = controller;
    //}
}
