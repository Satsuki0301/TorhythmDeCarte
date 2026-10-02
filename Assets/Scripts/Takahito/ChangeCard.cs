using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeCard : MonoBehaviour
{
    [SerializeField] private HandController handController;

    [SerializeField] private Button changeCardButton;

    [SerializeField] private Canvas canvas;
    //[SerializeField] private GameObject menu;
    [SerializeField] private Renderer _renderer;

    private bool isChange = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        changeCardButton.onClick.AddListener(OnChangeCard);
    }

    private void OnChangeCard()
    {
        //Canvas内のボタンを取得
        Button[] buttons = canvas.GetComponentsInChildren<Button>(true);
        Debug.Log(buttons.Length);
        if (isChange)
        {
            isChange = false;
            //menu.SetActive(false);
           _renderer.enabled = false;
            Debug.Log("チェンジカード終了");
            //ボタンを触れるようにする
            OnButton(buttons);
            return;
        }
        isChange = true;
        //menu.SetActive(true);
        _renderer.enabled = true;
        Debug.Log("チェンジカード開始");
        //ボタンを触れなくする
        IsButton(buttons);
    }

    //ボタンを触れなくする
    private void IsButton(Button[] buttons)
    {
       foreach (Button button in buttons)
       {
            button.interactable = (button == GetComponent<Button>());
       }
    }

    //ボタンを触れるようにする
    private void OnButton(Button[] buttons)
    {
        foreach (Button button in buttons)
        {
            button.interactable = true;
        }
    }

    //チェンジカード状態か確認
    public bool IsChangeCard()
    {
        return isChange;
    }

    //チェンジカードを終了
    public void BackChangeCard()
    {
        isChange = false;
        //Canvas�̃{�^�����擾���ĐG���悤�ɂ���
        Button[] buttons = canvas.GetComponentsInChildren<Button>(true);
        OnButton(buttons);
    }
}
