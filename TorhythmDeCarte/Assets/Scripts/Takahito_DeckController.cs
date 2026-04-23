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

    [SerializeField] GameObject cardObj;
    [SerializeField] GameObject hand;
    int startHands = 4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //起動したらHandにカード生成
        for (int i = 0; i < startHands; i++)
        {
            Spawn();
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    //カード生成
    protected GameObject Spawn()
    {
        return Instantiate(cardObj, hand.transform);
    }
}
