using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// アタッチされたオブジェクトがクリックされた時に削除する
/// </summary>
public class ClickToDelete : MonoBehaviour
{
    //シーン名称を受け取るための変数
    private string sceneName;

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
        //現在シーンがショップなら
        if (sceneName == "ShopScene")
        {
            //デッキにカードを追加する処理
            Debug.Log("カードを購入したような気がする");

            //このスクリプトがアタッチされたオブジェクトを削除
            Destroy(gameObject);
        }
    }
}
