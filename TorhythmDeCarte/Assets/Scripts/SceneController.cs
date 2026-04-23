using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    //クリックしたカードを表示させるための変数
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite newSprite;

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

    /// <summary>
    /// カードの画像をクリックしたときにUIとして画像を表示する
    /// </summary>
    public void OpenPopupButton()
    {
        if (targetImage != null && newSprite != null)
        {
            //画像を変更
            targetImage.sprite = newSprite;

            //Imageを画像表示する
            targetImage.enabled = true;
        }
    }

    /// <summary>
    /// 画像を非表示にする
    /// </summary>
    public void ClosePopupButton()
    {
        //Imageを非表示にする
        targetImage.enabled = false;
    }
}
