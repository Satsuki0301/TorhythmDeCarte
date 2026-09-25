using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

/// <summary>
/// ショップシーンをコントロールする
/// </summary>
public class ShopSceneController : MonoBehaviour
{
    //取得するアイテムの枚数
    private const int itemsQuantity = 3;

    //変更したいオブジェクトの画像の配列
    [SerializeField] private SpriteRenderer[] targetSprites;

    //変更したい画像の配列(全種類のアイテムを格納する予定)
    //開発するアイテム量の想定が軽量なためインスペクター指定のほうがよさそう
    [SerializeField] private Sprite[] allItemsSprites;

    //所持しているゴールドを表示するテキスト
    [SerializeField] private TextMeshProUGUI goldText;

    //ショップシーンが読み込まれたときに動作する
    private void Start()
    {
        //所持しているゴールドの枚数をテキスト表示する
        goldText.text = RunManager.Instance.PlayerGold.ToString();

        //ランダムな3種類のアイテムをスポーンさせる
        RandomItemSpawn();
    }

    /// <summary>
    /// インスペクターで指定したアイテムをランダムで３種類指定する
    /// </summary>
    private void RandomItemSpawn()
    {
        //重複を排除、ランダムにシャッフルして、指定枚数だけ取り出してリスト化
        List<Sprite> selectedSprites = allItemsSprites.Distinct().OrderBy(x => System.Guid.NewGuid()).Take(itemsQuantity).ToList();

        //変更されるカードの画像枚数分
        for (int i = 0; i < itemsQuantity; i++)
        {
            // 画像を変更する
            targetSprites[i].sprite = selectedSprites[i];
        }
    }
}
