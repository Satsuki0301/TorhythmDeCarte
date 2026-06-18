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
    private Takahito_HandController handController;

    //保存用変数
    private GameObject drawCard;

    //オブジェクト
    [SerializeField] private GameObject cardObj;
    [SerializeField] private GameObject hand;

    //[SerializeField] private ExcelExample excelExample;
    [SerializeField] private Card cardDate;

    //スタートに必要な変数
    private int startHands = 4;
    private float cardSize = 2f;
    int x = -5;
    int y = -4;
    //カードイラストのリスト
    [SerializeField] Sprite[] sprite = new Sprite[3];

    //デッキログのリスト
    private List<CardData> deckList = new List<CardData>();
    private List<GameObject> deckLogList = new List<GameObject>();
    //private GameObject CardObj;
    //private GameObject prameter;

    //List<EnemyData> list = new List<EnemyData>();
    private EnemyData list;
    int d0 = 0;
    int d1 = 1;
    int d2 = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 他スクリプトの宣言
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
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
    public void deckLogListAdd(GameObject deleteCard)
    {
        deckLogList.Add(deleteCard);
    }
    /*呼び出し用ここまで*/

    /*自分用(private)*/
    //カード生成の関数
    private GameObject Spawn(int i)
    {
        GameObject card = Instantiate(cardObj, new Vector3(-100, 0, 0), Quaternion.identity, hand.transform);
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

    private void test()
    {
        
        //list = tempmaster.dataArray[0];
        for ( int i = 0; i <= 2; i++)
        {
            List<string> s = new List<string> { "Hp", "Debuff" };
            //var d = GetType().GetField("d" + i, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            //Debug.Log(d.GetValue(this));
            //string name = "hp" + i;
            //float hp = tempmaster.dataArray[0].;
            ;
        }
        

    }
}
