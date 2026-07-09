using UnityEngine;
using UnityEngine.UI;

public class Takahito_ChangeCard : MonoBehaviour
{

    [SerializeField] private Button changeCardButton;

    private bool isChange = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        changeCardButton.onClick.AddListener(ChangeCard);
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void ChangeCard()
    {
        if (isChange)
        {
            isChange = false;
            Debug.Log("カードを変更しない");
            return;
        }
        isChange = true;
        Debug.Log("カードを変更する");
        //やりたいことカード以外に触れなくする
    }


    public bool IsChangeCard()
    {
        return isChange;
    }
}
