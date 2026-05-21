using UnityEngine;
using UnityEngine.UI;

public class TutorialController : MonoBehaviour
{
    //クリックしたカードを表示させるための変数
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite newSprite;

    //カードをクリックした時に貼り付けるポップアップの宣言
    [SerializeField] private GameObject sceneImagePopup;

    /// <summary>
    /// カードの画像をクリックしたときにUIとして画像を表示する
    /// </summary>
    public void OpenPopupButton()
    {
        if (targetImage != null && newSprite != null)
        {
            //画像を変更
            targetImage.sprite = newSprite;

            //ポップアップを表示
            sceneImagePopup.SetActive(true);
        }
    }

    /// <summary>
    /// 画像を非表示にする
    /// </summary>
    public void ClosePopupButton()
    {
        //ポップアップを非表示にする
        sceneImagePopup.SetActive(false);
    }
}
