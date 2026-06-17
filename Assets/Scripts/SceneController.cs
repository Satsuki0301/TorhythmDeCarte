using System.Xml.Serialization;
using UnityEditor.SceneManagement;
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
        SceneManager.LoadScene("TakahitoScene");
    }

    /// <summary>
    /// ギャラリーを確認するボタン
    /// </summary>
    public void GalleryButton()
    {
        SceneManager.LoadScene("GalleryScene");
    }

    /// <summary>
    /// チュートリアル画面に遷移するボタン
    /// </summary>
    public void TutorialButton()
    {
        SceneManager.LoadScene("TutorialScene");
    }

    /// <summary>
    /// リズム画面に遷移するボタン(仮で遷移可能にするため)
    /// </summary>
    public void RhythmButton()
    {
        SceneManager.LoadScene("HayatoSScene");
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
