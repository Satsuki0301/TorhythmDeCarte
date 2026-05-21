using UnityEngine;

public class Takahito_DeckController : MonoBehaviour
{
    /*やること
     * カード生成
     * 手札に配る
     * 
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

    //スタートに必要な変数
    private int startHands = 4;
    private float cardSize = 2000f;
    //private GameObject CardObj;
    //private GameObject prameter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        //CardObj = GameObject.Find("CardTest");
        //起動したらHandにカード生成
        for (int i = 0; i < startHands; i++)
        {
            //カード生成
            drawCard = Spawn();
            
            //HandControllerのListに追加
            AddCard(drawCard);
        }
        //手札整理
        Invoke("ArrangeCards", 0.05f);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void TurnStartHand(int drawInt)
    {
        //Debug.Log("配る");
        for (int i = 0; i < drawInt; i++)
        {
            //カード生成
            drawCard = Spawn();
            drawCard.transform.localScale = new Vector2(cardSize, cardSize);
            //HandControllerのListに追加
            AddCard(drawCard);
        }

        //Debug.Log("手札整理");
        //手札整理
        Invoke("ArrangeCards", 0.05f);
    }

    //カード生成の関数
    private GameObject Spawn()
    {
        return Instantiate(cardObj, hand.transform);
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
}
