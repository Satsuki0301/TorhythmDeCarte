using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// アタッチされたオブジェクトがクリックされた時に削除する
/// </summary>
public class ClickToBuy : MonoBehaviour
{
    //シーン名称を受け取るための変数
    private string sceneName;

    //テキスト表示スクリプト
    [SerializeField] private DisplayTextController displayTextController;

    /// <summary>
    /// シーン読み込み時に動作
    /// </summary>
    private void Start()
    {
        //現在のシーン名称の取得
        sceneName = SceneManager.GetActiveScene().name;
    }

    /// <summary>
    /// クリックしたらこのスクリプトがアタッチされたオブジェクトを削除
    /// </summary>
    private void OnMouseDown()
    {
        //現在シーンがショップでゴールドが10以上なら
        if (sceneName == "ShopScene" && RunManager.Instance.PlayerGold >= 10)
        {
            //RunManagerのPlayerGoldを減らしたゴールドと同じにする
            RunManager.Instance.PlayerGold -= 10;

            //アイテムを追加する処理
            Debug.Log("レリックを購入したような気がする");

            //クリック時に、アタッチされたオブジェクトを削除
            Destroy(gameObject);
        }
        else
        {
            //ゴールドが足りないことを表示する
            displayTextController.TextDisplay("ゴールドが足りません！");
        }
    }
}
