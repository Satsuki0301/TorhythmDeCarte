using System.Collections.Generic;
using UnityEngine;

public class DeckController : MonoBehaviour
{
    //ほかのスクリプト呼び出し
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private Takahito_HandController handController;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Takahito_BattleContollre battleController;

    //カードコントローラーの宣言
    private CardController cardController;

    //保存用変数
    private GameObject drawCard;

    //オブジェクト
    [SerializeField] private GameObject cardObj;
    [SerializeField] private GameObject hand;

    //Excelデータ
    //[SerializeField] private ExcelExample excelExample;
    [SerializeField] private Card cardDate;

    //スタートに必要な変数
    private int startHands = 4;
    private const float cardSize = 0.2f;
    private const int x = -5;
    private const int y = -4;

    //デッキログのリスト
    private List<CardData> deckList = new List<CardData>();
    private List<GameObject> deckLogList = new List<GameObject>();
    //private GameObject CardObj;
    //private GameObject prameter;

    //固定数値
    private float invokeDelay = 0.05f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        Invoke("ArrangeCards", invokeDelay);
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

        //手札整理
        Invoke("ArrangeCards", invokeDelay);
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
        cardController = card.GetComponent<CardController>();
        cardController.StartSet(battleController);
        return card;
    }

    //HandControllerのListに追加の関数
    private void AddCard( GameObject cardObj)
    {
        handController.AddCards(cardObj);
    }

    //手札整理の関数
    private void ArrangeCards()
    {
        handController.CallArrangeCards();
    }
    /*自分用ここまで*/
}
