using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Xml.Serialization;

public class ShopController : MonoBehaviour
{
    //カードがある場所のパス
    private string cardsPath = "Cards";

    //取得するカードの枚数(3で固定)
    private const int cardsQuantity = 3;

    //カード表示の際の間隔と表示倍率
    private const float cardsInterval = 5f;
    private const float cardSize = 4f;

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
        //Resourcesフォルダ内のカードを配列に全て格納する
        GameObject[] allCards = Resources.LoadAll<GameObject>(cardsPath);

        //最終的に選択されたカードを格納するリスト
        List<GameObject> selectedPrefabs = new List<GameObject>();

        //選択されたカードを除外して再抽選するためのリスト
        List<GameObject> tempPrefabs = new List<GameObject>(allCards);

        //指定したカードの枚数分実行する
        for (int i = 0; i < cardsQuantity; i++)
        {
            //0～tempPrefabsの長さまでのランダムな数字を取得
            int randomNum = Random.Range(0, tempPrefabs.Count);

            //選択されたオブジェクトを格納
            selectedPrefabs.Add(tempPrefabs[randomNum]);

            //選択されたオブジェクトをtempPrefabsから削除
            tempPrefabs.RemoveAt(randomNum);
        }

        //指定したカードの枚数分実行する
        for (int i = 0; i < cardsQuantity; i++)
        {
            //カードを表示する位置
            Vector2 spawnPosition = new Vector2(cardsInterval * (i - 1), 0);

            //オブジェクトの生成
            GameObject selectedCard = Instantiate(selectedPrefabs[i], spawnPosition, Quaternion.identity);

            //生成したカードのサイズを変更
            selectedCard.transform.localScale = new Vector2(cardSize, cardSize);
        }
    }
}
