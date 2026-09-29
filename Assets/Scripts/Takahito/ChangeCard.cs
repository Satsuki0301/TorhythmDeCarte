using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeCard : MonoBehaviour
{
    [SerializeField] private HandController handController;

    [SerializeField] private Button changeCardButton;

    //[SerializeField] private GameObject targetObject;
    [SerializeField] private Canvas canvas;

    //List<GameObject> objects = new List<GameObject>();
    private bool isChange = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        changeCardButton.onClick.AddListener(OnChangeCard);
    }

    private void OnChangeCard()
    {
        //Canvasのボタンをリストで取得
        Button[] buttons = canvas.GetComponentsInChildren<Button>(true);
        Debug.Log(buttons.Length);
        if (isChange)
        {
            isChange = false;
            Debug.Log("カードを変更しない");
            //ボタンを触れる
            OnButton(buttons);
            return;
        }
        isChange = true;
        Debug.Log("カードを変更する");
        //ボタンを触れない
        IsButton(buttons);
    }

    //ボタンを触れない
    private void IsButton(Button[] buttons)
    {
       foreach (Button button in buttons)
       {
            button.interactable = (button == GetComponent<Button>());
       }
    }

    //ボタンを触れる
    private void OnButton(Button[] buttons)
    {
        //リストのボタンを触れるようにする
        foreach (Button button in buttons)
        {
            button.interactable = true;
        }
    }


    public bool IsChangeCard()
    {
        return isChange;
    }

    public void BackChangeCard()
    {
        isChange = false;
        //Canvasのボタンを取得して触れるようにする
        Button[] buttons = canvas.GetComponentsInChildren<Button>(true);
        OnButton(buttons);
    }
}
