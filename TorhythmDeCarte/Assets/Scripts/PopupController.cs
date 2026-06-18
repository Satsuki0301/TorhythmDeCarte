using UnityEngine;
using UnityEngine.UI;

public class PopupController : MonoBehaviour
{
    //クリックしたオブジェクトを表示させるための変数
    [SerializeField] private Image targetImage;
    [SerializeField] private Sprite newSprite;

    //オブジェクトをクリックした時に貼り付けるポップアップの宣言
    [SerializeField] private GameObject imagePopup;

    /// <summary>
    /// オブジェクトの画像をクリックしたときに拡大した画像を表示する
    /// </summary>
    public void OpenPopupButton()
    {
        //変更したいImageと新しい画像がセットされている場合
        if (targetImage != null && newSprite != null)
        {
            //画像を変更
            targetImage.sprite = newSprite;

            //ポップアップを表示
            imagePopup.SetActive(true);
        }
    }

    /// <summary>
    /// 拡大した画像を非表示にする
    /// </summary>
    public void ClosePopupButton()
    {
        //ポップアップを非表示
        imagePopup.SetActive(false);
    }
}
