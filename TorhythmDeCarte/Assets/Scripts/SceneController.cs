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
    public void GallerytButton()
    {
        SceneManager.LoadScene("GalleryScene");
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
