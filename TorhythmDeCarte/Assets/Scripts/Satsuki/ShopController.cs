using System.Collections.Generic;
using UnityEngine;
using System.Linq;

/// <summary>
/// ショップシーンをコントロールする
/// </summary>
public class ShopController : MonoBehaviour
{
    //取得するカードの枚数
    private const int cardsQuantity = 3;

    //変更したいオブジェクトの画像の配列
    [SerializeField] private SpriteRenderer[] targetSprites;

    //変更したい画像の配列(全種類のカードを格納する)
    //開発するカード量の想定が軽量なためインスペクター指定のほうがよさそう
    [SerializeField] private Sprite[] allCardSprites;

    //ショップシーンが読み込まれたときに動作する
    private void Start()
    {
        RandomItemSpawn();
    }

    /// <summary>
    /// Assets/Resourceフォルダからランダムで3つ取得し画面に表示する
    /// </summary>
    private void RandomItemSpawn()
    {
        //重複を排除、ランダムにシャッフルして、指定枚数だけ取り出してリスト化
        List<Sprite> selectedSprites = allCardSprites.Distinct().OrderBy(x => System.Guid.NewGuid()).Take(cardsQuantity).ToList();

        //変更されるカードの画像枚数分
        for (int i = 0; i < cardsQuantity; i++)
        {
            // 画像を変更する
            targetSprites[i].sprite = selectedSprites[i];
        }
    }
}
