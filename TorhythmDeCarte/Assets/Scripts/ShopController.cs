using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Xml.Serialization;

public class ShopController : MonoBehaviour
{
    //カードのパスを指定
    private string cardsPath = "Cards";

    //取得するカードの枚数
    private const int cardsQuantity = 3;

    //カード表示の際の間隔と表示倍率
    private const float cardsInterval = 5f;
    private const float cardSize = 4f;

    private void Start()
    {
        RandomItemSpawn();
    }

    /// <summary>
    /// Objectsフォルダからランダムで3つ取得し画面に表示する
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

    //アイテムにカーソルを合わせてクリックしたらそのアイテムを削除

    //private void Update()
    //{
    //    // マウスの左クリックを検知
    //    if (Input.GetMouseButtonDown(0))
    //    {
    //        // マウス位置からRay（光線）を飛ばす
    //        Vector2 rayPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    //        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.zero);

    //        // Rayがコライダーに当たった場合
    //        if (hit.collider != null)
    //        {
    //            // 当たったGameObjectを削除
    //            Destroy(hit.collider.gameObject);
    //        }
    //    }
    //}
}
