using System.Collections.Generic;
using UnityEngine;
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

    //ScriptableObjectの変数をエクセルからデータ取得して格納
    [SerializeField] private Relic relic;

    /// レリックが持つデータ
    public class RelicListData
    {
        public int RelicInt;        //レリックの効果量
        public string RelicName;    //レリック名
        public Sprite RelicSprite;  //レリックの画像
        public string RelicEffect;  //レリックの効果
    }

    //ショップシーン用のレリックリストを作成する
    [SerializeField] public List<RelicListData> shopRelicList = new();

    //ショップシーンが読み込まれたときに動作する
    private void Awake()
    {
        //所持しているゴールドの枚数をテキスト表示する
        goldText.text = RunManager.Instance.PlayerGold.ToString();

        //ランダムな3種類のアイテムを画像出力させ、
        //出現させたレリックのデータをリストに登録する
        RandomRelicSpawn(RandomRelicSet());
    }

    /// <summary>
    /// インスペクターで指定したアイテムをランダムで３種類指定する
    /// </summary>
    private void RandomRelicSpawn(int[] selectNumbers)
    {
        //変更されるカードの画像枚数分
        for (int i = 0; i < itemsQuantity; i++)
        {
            // 画像を変更する
            targetSprites[i].sprite = allItemsSprites[selectNumbers[i]];
        }
    }

    /// <summary>
    /// 指定した個数分のランダムな重複しない番号を生成する
    /// </summary>
    private int[] RandomRelicSet()
    {
        //レリックの個数分のIDを作り、配列に格納
        int[] idNumbers = { 0, 1, 2, 3, 4 };

        //配列をシャッフルする
        for (int i = 0; i < idNumbers.Length - 1; i++)
        {
            //配列内のランダムな数字を取得する
            int randomNum = Random.Range(0, i + 1);

            //確認中の要素の中身とランダムな要素の中身を交換する
            int temp = idNumbers[i];
            idNumbers[i] = idNumbers[randomNum];
            idNumbers[randomNum] = temp;
        }

        //最初の3つのIDを取得
        int[] resultId = {idNumbers[0], idNumbers[1], idNumbers[2]};

        //resultId配列のrelicIdを利用して、レリックのデータを取得して格納する
        for (int i = 0; i < resultId.Length; i++)
        {
            //ステータス増加数のデータ取得
            shopRelicList[i].RelicInt = relic.dataArray[resultId[i]].Relicint;

            //レリック名のデータ取得
            shopRelicList[i].RelicName = relic.dataArray[resultId[i]].Relicname;

            //レリックの画像を取得
            shopRelicList[i].RelicSprite = allItemsSprites[resultId[i]];

            //レリックの効果のデータ取得
            shopRelicList[i].RelicEffect = relic.dataArray[resultId[i]].Reliceffect;

            Debug.Log(shopRelicList[i].RelicInt);
            Debug.Log(shopRelicList[i].RelicName);
            Debug.Log(shopRelicList[i].RelicSprite);
            Debug.Log(shopRelicList[i].RelicEffect);
        }

        return resultId;
    }
}
