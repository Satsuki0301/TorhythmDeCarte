using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class Takahito_CardController : MonoBehaviour//,IDragHandler, IEndDragHandler, IBeginDragHandler//,IPointerEnterHandler, IPointerExitHandler
{
    /*
     * やること
     * カードのドラッグ＆ドロップ
     * カード事の効果実装
     * 
     */

    //ほかのスクリプト呼び出し
    private Takahito_HandController handController;
    private Takahito_PlayerController playerController;
    //親の情報を入れる変数
    Transform cardParent;
    //判定用
    CanvasGroup canvasGroup;

    // 浮かせる高さ
    private float hoverHeight = 0.2f;
    // 浮かせる速度
    private float moveSpeed = 5f;

    private Vector3 originalPosition;
    private Vector3 targetPosition;

    //Excelデータ

    //テスト用
    private int costs;
    private int cost11 = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        playerController = GameObject.Find("Player").GetComponent<Takahito_PlayerController>();
        canvasGroup = GetComponent<CanvasGroup>();
        //rend = GetComponent<Renderer>();



    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnMouseEnter()
    {
        Debug.Log("重なった");
    }

    private void OnMouseDrag()
    {
        Debug.Log("つかんだ");
    }

    //ドラッグ関数
    //public void OnBeginDrag(PointerEventData eventData)
    //{
    //    //親を持ってくる
    //    cardParent = transform.parent;
    //    transform.SetParent(cardParent, false);
    //    canvasGroup.blocksRaycasts = false;
    //    //Debug.Log(cardParent);
    //}
    //public void OnDrag(PointerEventData eventData)
    //{
    //    transform.position = eventData.position;
    //}

    //public void OnEndDrag(PointerEventData eventData)
    //{
    //    transform.SetParent(cardParent, false);
    //    canvasGroup.blocksRaycasts = true;
    //    handController.CallArrangeCards();
    //}

    //public void OnPointerExit(PointerEventData eventData)
    //{
    //    //Debug.Log("離れた");
    //    //targetPosition = originalPosition + Vector3.up * hoverHeight;
    //}

    //public void OnPointerEnter(PointerEventData eventData)
    //{
    //    //Debug.Log("重なった");
    //    //targetPosition = originalPosition + Vector3.up * hoverHeight;
    //}

    /*呼び出し用関数*/
    public void useCard()
    {
        Debug.Log("使った");
        useCost();
        handController.myListPosition(this.gameObject);
        cardDestroy();
        //return;
    }

    /*このスクリプトで使う関数*/
    //コスト使用
    private void useCost()
    {
        Debug.Log(costs);
        playerController.costDecrease(cost11);
    }

    private void cardDestroy()
    {
        Destroy(this.gameObject);
    }

}
