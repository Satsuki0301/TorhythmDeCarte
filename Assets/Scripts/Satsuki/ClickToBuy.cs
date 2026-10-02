using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// カードの購入に関わるスクリプト
/// </summary>
public class ClickToBuy : MonoBehaviour
{
    //所持しているゴールドを表示するテキスト
    [SerializeField] private TextMeshProUGUI goldText;

    //プレイヤーに向けた通知用テキスト
    [SerializeField] private TextMeshProUGUI displayText;

    //ショップシーン管理スクリプト
    [SerializeField] private ShopSceneController shopSceneController;

    //ショップに陳列されているレリックデータ(1個分)
    private RelicListData shopRelic;

    //このスクリプトがアタッチされているGameObjectの番号
    [SerializeField] private int shopRelicListNum;

    //レリック取得時の効果を表示するテキスト
    [SerializeField] private TextMeshProUGUI relicNameText; //レリックの名前
    [SerializeField] private TextMeshProUGUI relicEffect;   //レリックの効果
    [SerializeField] private TextMeshProUGUI relicInt;      //取得時効果値

    /// <summary>
    /// レリックデータの取得とテキスト表示
    /// </summary>
    private void Start()
    {
        //ショップ内のレリックデータをこのスクリプトのリストに登録する
        shopRelic = shopSceneController.shopRelicList[shopRelicListNum];

        //レリックの詳細を画面上に表示する
        relicNameText.text = shopRelic.RelicName;
        relicEffect.text = shopRelic.RelicEffect;
        relicInt.text = shopRelic.RelicInt.ToString();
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
            goldText.text = RunManager.Instance.PlayerGold.ToString() + "Gold";

            //RunManagerのRelicListNumを呼び出し、格納するリストを徐々に増やしていく
            int relicListNum = RunManager.Instance.RelicListNum;

            //アイテムを追加する処理
            //RunManagerのHaveRelicDataにShopSceneControllerのShopRelicListを追加する処理が必要
            RunManager.Instance.HaveRelicData[relicListNum] = shopRelic;

            //RunManagerのプレイヤーステータスをレリックによって変動させる
            switch (shopRelic.RelicEffect)
            {
                case "HpUp":
                    RunManager.Instance.PlayerHp += shopRelic.RelicInt;
                    Debug.Log("HPが" + shopRelic.RelicInt + "増えました。");
                    Debug.Log("RunManagerのHPは現在、" + RunManager.Instance.PlayerHp + "です。");
                    break;

                case "AttackUp":
                    RunManager.Instance.PlayerAttackReset += shopRelic.RelicInt;
                    Debug.Log("Attackが" + shopRelic.RelicInt + "増えました。");
                    Debug.Log("RunManagerのAttackは現在、" + RunManager.Instance.PlayerAttackReset + "です。");
                    break;

                case "GuardUp":
                    RunManager.Instance.PlayerGuardReset += shopRelic.RelicInt;
                    Debug.Log("Guardが" + shopRelic.RelicInt + "増えました。");
                    Debug.Log("RunManagerのGuardは現在、" + RunManager.Instance.PlayerGuardReset + "です。");
                    break;

                case "CostUp":
                    RunManager.Instance.CostReset += shopRelic.RelicInt;
                    Debug.Log("Costが" + shopRelic.RelicInt + "増えました。");
                    Debug.Log("RunManagerのCostは現在、" + RunManager.Instance.CostReset + "です。");
                    break;
            }

            //RunManagerのRelicListNumを増加させる
            RunManager.Instance.RelicListNum++;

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
