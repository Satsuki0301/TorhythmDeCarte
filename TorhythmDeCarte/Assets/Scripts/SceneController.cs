using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    /// <summary>
    /// タイトルに戻るボタン
    /// </summary>
    public void TitleButton()
    {
        SceneManager.LoadScene("TitleScene");
    }

    /// <summary>
    /// ゲームをスタートするボタン
    /// </summary>
    public void StartButton()
    {
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// ギャラリーを確認するボタン
    /// </summary>
    public void GalleryButton()
    {
        SceneManager.LoadScene("GalleryScene");
    }

    /// <summary>
    /// クリア画面に遷移するボタン(仮で遷移可能にするため)
    /// </summary>
    public void ClearButton()
    {
        SceneManager.LoadScene("ClearScene");
    }

    /// <summary>
    /// ショップ画面に遷移するボタン(仮で遷移可能にするため)
    /// </summary>
    public void ShopButton()
    {
        SceneManager.LoadScene("ShopScene");
    }

    /// <summary>
    /// ゲームを終了するボタン
    /// </summary>
    public void ExitButton()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
