using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class Takahito_CardController : MonoBehaviour,IDragHandler, IEndDragHandler, IBeginDragHandler//,IPointerEnterHandler, IPointerExitHandler
{
    /*
     * やること
     * カードのドラッグ＆ドロップ
     * カード事の効果実装
     * 
     */

    //[SerializeField] Takahito_HandController handController;
    private Takahito_HandController handController;
    //GameObject handController;
    Transform cardParent;
    CanvasGroup canvasGroup;

    // 浮かせる高さ
    private float hoverHeight = 0.2f;
    // 浮かせる速度
    private float moveSpeed = 5f;

    private Vector3 originalPosition;
    private Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handController = GameObject.Find("Hand").GetComponent<Takahito_HandController>();
        canvasGroup = GetComponent<CanvasGroup>();
        //rend = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //親を持ってくる
        cardParent = transform.parent;
        transform.SetParent(cardParent, false);
        canvasGroup.blocksRaycasts = false;
        //Debug.Log(cardParent);
    }
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(cardParent, false);
        canvasGroup.blocksRaycasts = true;
        handController.CallArrangeCards();
        //EndDragAction?.Invoke(eventData);
        //Debug.Log(cardParent);
        //rectTransform.anchoredPosition = cardParent;
    }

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

    public void useCard()
    {
        Debug.Log("使った");
        handController.myListPosition(this.gameObject);
        Destroy(this.gameObject);
        //return;
    }

}
