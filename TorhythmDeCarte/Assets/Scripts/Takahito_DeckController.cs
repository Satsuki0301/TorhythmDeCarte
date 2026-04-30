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

    private GameObject CardObj;
    private GameObject drawCard;
    [SerializeField] GameObject cardObj;
    [SerializeField] GameObject hand;
    [SerializeField] Takahito_HandController handController;
    int startHands = 4;
    GameObject prameter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CardObj = GameObject.Find("CardTest");
        //起動したらHandにカード生成
        for (int i = 0; i < startHands; i++)
        {
            drawCard = Spawn();
            AddCard(drawCard);
        }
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
            drawCard = Spawn();
            AddCard(drawCard);
        }
    }

    //カード生成
    private GameObject Spawn()
    {
        return Instantiate(cardObj, hand.transform);
    }

    private void AddCard( GameObject cardObj)
    {
        handController.AddCards(cardObj);
    }
}
