using UnityEngine;

public class T_test : MonoBehaviour
{

    //e‚Ìî•ñ‚ğ“ü‚ê‚é•Ï”
    Transform cardParent;
    private Vector3 offset;
    private bool isDragging = false;
    Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        Debug.Log("‚Â‚©‚ñ‚¾");
        //e‚ğ‚Á‚Ä‚­‚é
        //cardParent = transform;
        //Debug.Log(cardParent);
        //transform.SetParent(cardParent, false);
        pos = transform.position;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - mousePosition;
        isDragging = true;
    }

    private void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mousePosition + offset;
        }
    }

    private void OnMouseUp()
    {
        //transform.SetParent(cardParent, false);
        transform.position = pos;
        isDragging = false;
    }
}
