using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Takahito_HandController : MonoBehaviour
{
    /*
     * やること
     * カードを固定
     * カードを整理
     * 使う判定
     */

    List<GameObject> cards = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //ArrangeCards();
    }

    //呼び出し用(public)
    //手札のカードリストに追加
    public void AddCards(GameObject cardObj)
    {
        cards.Add(cardObj);
        Debug.Log(cards.Count);
    }

    public void CallArrangeCards()
    {
        ArrangeCards();
    }

    //自分用(private)
    //手札の整理
    private void ArrangeCards()
    {
        //Debug.Log(childCanvase);
        for (int i = 0; i < cards.Count; i++)
        {
            //中心を0
            float center = (cards.Count - 1) / 2.0f;
            //カードの間隔
            float interval = 150.0f;
            //カードの位置
            float x = (i - center) * interval;
            cards[i].transform.localPosition = new Vector3(x, 0, 0);
        }
    }


}
