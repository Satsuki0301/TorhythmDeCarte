using TMPro;
using UnityEngine;

/// <summary>
/// マップの移動不可メッセージやショップのコイン不足などを
/// UIで表示するためのスクリプト
/// </summary>
public class DebugTextController : MonoBehaviour
{
    //同じシーン内のテキストUI
    [SerializeField] private TextMeshProUGUI textUI;

    //テキストUIに付与したい言葉
    [SerializeField] private string debugText;

    /// <summary>
    /// 外部で発火させるスクリプト
    /// 指定した文章をtextUIに載せて表示する
    /// </summary>
    public void ShowText_Map()
    {
        //[SerializeField]で指定した文章をテキストに登録
        textUI.text = debugText;
    }
}
