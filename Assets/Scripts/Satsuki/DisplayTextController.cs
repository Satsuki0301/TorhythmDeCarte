using TMPro;
using UnityEngine;

/// <summary>
/// マップの移動不可メッセージやショップのコイン不足などを
/// UIで表示するためのスクリプト
/// </summary>
public class DisplayTextController : MonoBehaviour
{
    //同じシーン内のテキストUI
    [SerializeField] private TextMeshProUGUI textUI;

    /// <summary>
    /// 外部で発火させるスクリプト
    /// 指定した文章をtextUIに載せて表示する
    /// </summary>
    /// <param name="displayedText">表示させたいテキスト</param>
    public void TextDisplay(string displayedText)
    {
        //指定した文章をテキストに登録して表示
        textUI.text = displayedText;
    }
}
