using TMPro;
using UnityEngine;

public class ClickToBuy : MonoBehaviour
{
    //所持しているゴールドを表示するテキスト
    [SerializeField] private TextMeshProUGUI goldText;

    //プレイヤーに向けた通知用テキスト
    [SerializeField] private TextMeshProUGUI displayText;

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

            //アイテムを追加する処理
            Debug.Log("レリックを購入したような気がする");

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
