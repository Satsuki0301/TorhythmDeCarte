using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// アタッチしたオブジェクトを別で用意したポップアップに貼り付ける
/// </summary>
public class PopupController : MonoBehaviour
{
    //ポップアップ側のImageコンポーネント
    [SerializeField] private Image targetImage;

    //UIに貼り付ける画像
    [SerializeField] private Sprite newSprite;

    //オブジェクトをクリックした時に貼り付けるポップアップの宣言
    [SerializeField] private GameObject imagePopup;

    //
    [SerializeField] private string cardEffect;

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
