using TMPro;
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

    //クリック時に表示するためのテキストUI
    [SerializeField] private TextMeshProUGUI popupTextUI;

    //テキストUIの内容
    [SerializeField] private string popupText;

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

            //テキストを表示する
            popupTextUI.text = popupText;

            //ポップアップを表示
            imagePopup.SetActive(true);
        }
    }

    /// <summary>
    /// 拡大した画像を非表示にする
    /// </summary>
    public void ClosePopupButton()
    {
        //テキストを初期化
        popupTextUI.text = "";

        //ポップアップを非表示
        imagePopup.SetActive(false);
    }
}
