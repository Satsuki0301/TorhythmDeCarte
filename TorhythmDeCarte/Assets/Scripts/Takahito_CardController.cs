using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Takahito_CardContolre : MonoBehaviour,IDragHandler, IBeginDragHandler, IEndDragHandler
{
    /*
     * やること
     * カードのドラッグ＆ドロップ
     * カード事の効果実装
     * 
     */

    //[SerializeField] GameObject CardObj;
    Transform cardParent;

    // 浮かせる高さ
    public float hoverHeight = 0.2f;
    // 浮かせる速度
    public float moveSpeed = 5f;

    private Vector3 originalPosition;
    private Vector3 targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        cardParent = transform.parent;
        transform.SetParent(cardParent.parent, false);
    }
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(cardParent, false);
    }
    void OnMouseEnter()
    {
        targetPosition = originalPosition + Vector3.up * hoverHeight;
    }

    // マウスがカードから離れた瞬間
    void OnMouseExit()
    {
        targetPosition = originalPosition;
    }
}
