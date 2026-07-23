using UnityEngine;
using UnityEngine.UI;

public class ChangeCard : MonoBehaviour
{

    [SerializeField] private Button changeCardButton;

    private bool isChange = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        changeCardButton.onClick.AddListener(OnChangeCard);
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void OnChangeCard()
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

    public void BackChangeCard()
    {
        isChange = false;
    }
}
