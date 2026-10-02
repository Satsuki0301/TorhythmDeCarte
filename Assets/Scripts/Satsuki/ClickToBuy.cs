using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ClickToBuy : MonoBehaviour
{
    //所持しているゴールドを表示するテキスト
    [SerializeField] private TextMeshProUGUI goldText;

    //プレイヤーに向けた通知用テキスト
    [SerializeField] private TextMeshProUGUI displayText;

    //ショップシーン管理スクリプト
    [SerializeField] private ShopSceneController shopSceneController;

    //ショップに陳列されているレリックデータ(1個分)
    private ShopSceneController.RelicListData shopRelic;

    private void Start()
    {
        //ショップ内のレリックデータをこのスクリプトのリストに登録する
        shopRelic = shopSceneController.shopRelicList[0];
    }

    /// <summary>
    /// クリックしたらこのスクリプトがアタッチされたオブジェクトを削除
    /// </summary>
    private void OnMouseDown()
    {
        //ゴールドが10以上の場合
        if (RunManager.Instance.PlayerGold >= 10)
        {
            //RunManagerのPlayerGoldを10消費する
            RunManager.Instance.PlayerGold -= 10;

            //購入後のゴールドを表示する処理
            goldText.text = RunManager.Instance.PlayerGold.ToString();

            Debug.Log("処理前");

            //アイテムを追加する処理
            //RunManagerのHaveRelicDataにShopSceneControllerのShopRelicListを追加する処理が必要
            RunManager.Instance.HaveRelicData[0] = shopRelic;

            Debug.Log(RunManager.Instance.HaveRelicData[0].RelicInt);
            Debug.Log(RunManager.Instance.HaveRelicData[0].RelicName);
            Debug.Log(RunManager.Instance.HaveRelicData[0].RelicSprite);
            Debug.Log(RunManager.Instance.HaveRelicData[0].RelicEffect);
            Debug.Log("処理後");

            //クリック時に、アタッチされたオブジェクトを削除
            Destroy(gameObject);
        }
        else
        {
            //ゴールドが足りないことを表示する
            displayText.text = "ゴールドが足りません！";
        }
    }
}
