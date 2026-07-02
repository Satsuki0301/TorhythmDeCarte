using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class Takahito_HandController : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private Takahito_StatusController statusController;
    [SerializeField] private Takahito_DeckController deckController;

    //カードがある位置の保管リスト
    private List<GameObject> handList = new List<GameObject>();
    private List<GameObject> deckLoghList = new List<GameObject>();

    //ハンドの親オブジェクト
    [SerializeField]private Transform parentObject;

    /*定数*/
    //手札整理用の初期場所
    private int x = -5;
    private float cardWidth = 1.5f;
    private float cardHeight = -4.0f;
    private float cardDepth = 0.0f;

    //手札整理の遅延時間
    private float delay = 0.05f;
    /*変数ここまで*/

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //他スクリプトの宣言
        //statusController = GameObject.Find("StatusSystem").GetComponent<Takahito_StatusController>();
        //deckController = GameObject.Find("Deck").GetComponent<Takahito_DeckController>();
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
    public void MyListPosition(GameObject my)
    {
        //使ったカード自身を手札リストから抜く
        int myIndex = handList.IndexOf(my);
        //deckLogリストに入れてから抜く
        //deckLoghList.Add(handList[myIndex]);
        deckController.DeckLogListAdd(handList[myIndex]);
        handList.RemoveAt(myIndex);
        //deckLogの更新
        statusController.DeckLog(deckLoghList.Count);
        //手札整理
        Invoke("ArrangeCards", delay);
    }

    //ターン終了時の手札破棄
    public void TurnEnd()
    {
        HandDiscard();
    }

    /*自分用(private)*/
    //手札の整理
    private void ArrangeCards()
    {
        for (int i = 0; i < handList.Count; i++)
        {
            //初期位置から順番にカードの位置をずらしていく
            handList[i].transform.localPosition = new Vector3((x + i * cardWidth), cardHeight, cardDepth);
        }
    }

    //手札の破棄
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

        //Handに残っているカードを消す
        for (int i = parentObject.childCount - 1; i >= 0; i--)
        {
            Debug.Log(parentObject.childCount);
            DestroyImmediate(parentObject.GetChild(i).gameObject);
        }

        //deckLogの更新
        statusController.DeckLog(deckLoghList.Count);
    }
    /*自分用ここまで*/
}
