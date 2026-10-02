using System.Collections.Generic;
using UnityEngine;

public class HandController : MonoBehaviour
{

    //ほかのスクリプト呼び出し
    [SerializeField] private TextController textController;
    [SerializeField] private DeckController deckController;
    [SerializeField] private BattleContollre battleContollre;
    private CardController cardController;

    //カードがある位置の保管リスト
    private List<GameObject> handList = new List<GameObject>();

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

    /*呼び出し用(public)*/
    //手札のカードリストに追加
    public void AddCards(GameObject cardObj)
    {
        handList.Add(cardObj);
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
        handList.RemoveAt(myIndex);
        textController.UseCardNull();
        //手札整理
        Invoke("ArrangeCards", delay);
    }

    //ターン終了時の手札破棄
    public void TurnEnd()
    {
        HandDiscard();
    }

    public List<GameObject> HandList()
    {
        return handList;
    }

    /*自分用(private)*/
    //手札の整理
    private void ArrangeCards()
    {
        for (int i = 0; i < handList.Count; i++)
        {
            //初期位置から順番にカードの位置をずらしていく
            handList[i].transform.localPosition = new Vector3((x + i * cardWidth), cardHeight, cardDepth);
            cardController = handList[i].GetComponent<CardController>();
            cardController.PositionSet(new Vector3((x + i * cardWidth), cardHeight, cardDepth));
        }
    }

    //手札の破棄
    private void HandDiscard()
    {
        //手札をすべて破棄する
        //手札が0なら飛ばす
        if (parentObject == null)
        {
            return;
        }

        //後ろから削除しないとエラーになる場合がある
        //handListからdeckLogListに移す
        for (int i = handList.Count-1; i >= 0; i--)
        {
            handList.RemoveAt(i);
        }

        //Handに残っているカードを消す
        for (int i = parentObject.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(parentObject.GetChild(i).gameObject);
        }

        //deckLogの更新
        //statusController.DeckLog(deckLoghList.Count);
    }
    /*自分用ここまで*/
}
