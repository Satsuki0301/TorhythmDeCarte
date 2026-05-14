using NUnit.Framework;
using System;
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

    //ほかのスクリプト呼び出し
    private Takahito_StatusController statusController;

    //カードがある位置の保管リスト
    private List<GameObject> handList = new List<GameObject>();
    private List<GameObject> deckLoghList = new List<GameObject>();

    [SerializeField]private Transform parentObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
    }

    // Update is called once per frame
    void Update()
    {
        //ArrangeCards();
    }

    /*呼び出し用(public)*/
    //手札のカードリストに追加
    public void AddCards(GameObject cardObj)
    {
        handList.Add(cardObj);
        Debug.Log(handList.Count);
    }

    //手札整理の呼び出し用
    public void CallArrangeCards()
    {
        ArrangeCards();
    }

    //カードを使用したときにリストから削除
    public void myListPosition(GameObject my)
    {
        //使ったカード自身を手札リストから抜く
        int myIndex = handList.IndexOf(my);
        //deckLogリストに入れてから抜く
        deckLoghList.Add(handList[myIndex]);
        handList.RemoveAt(myIndex);
        //deckLogの更新
        statusController.DeckLog(deckLoghList.Count);
        //手札整理
        Invoke("ArrangeCards", 0.05f);
    }

    public void TurnEnd()
    {
        HandDiscard();
    }

    //自分用(private)
    //手札の整理
    private void ArrangeCards()
    {
        //Debug.Log(childCanvase);
        for (int i = 0; i < handList.Count; i++)
        {
            //中心を0
            float center = (handList.Count - 1) / 2.0f;
            //カードの間隔
            float interval = 150.0f;
            //カードの位置
            float x = (i - center) * interval;
            handList[i].transform.localPosition = new Vector3(x, 0, 0);
        }
    }

    private void HandDiscard()
    {
        //手札をすべて破棄する
        //手札が0なら飛ばす
        if (parentObject == null)
        {
            Debug.Log(parentObject);
            return;
        }

        //後ろから削除しないとエラーになる場合がある
        //handListからdeckLogListに移す
        for (int i = handList.Count-1; i >= 0; i--)
        {
            deckLoghList.Add(handList[i]);
            handList.RemoveAt(i);
            Debug.Log(handList.Count);
        }

        //Hand(Canvas)に残っているカードを消す
        for (int i = parentObject.childCount - 1; i >= 0; i--)
        {
            Debug.Log(parentObject.childCount);
            DestroyImmediate(parentObject.GetChild(i).gameObject);
        }

        //deckLogの更新
        statusController.DeckLog(deckLoghList.Count);
    }
}
