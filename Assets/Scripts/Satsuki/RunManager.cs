using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// シーン遷移されると困る変数等の格納場所
/// </summary>
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    //現在のノード(初期値は0)
    public int CurrentNodeId = 0;

    //マップのデータ(初期値はnull)
    public List<MapSceneController.NodeData> MapData = new();

    //マップシーンで描画するプレイヤーの位置(初期値は(-300, 0))
    public Vector2 PlayerIconPosition = new Vector2(-300, 0);

    //プレイヤーのHP(初期値は50)
    public int PlayerHp = 50;

    //プレイヤーの基礎攻撃力(初期値は0)
    public int PlayerAttackReset = 0;

    //プレイヤーの基礎防御力(初期値は0)
    public int PlayerGuardReset = 0;

    //プレイヤーが所持しているゴールド(初期値は0)
    public int PlayerGold = 0;

    //プレイヤーの基礎コスト(初期値は8)
    public int CostReset = 8;

    //レリックリストの番号(初期値は0)
    public int RelicListNum = 0;

    //レリックのリスト(ショップは最大3回なので9個のデータを作成する)
    public List<RelicListData> HaveRelicData = new List<RelicListData>(9);

    //ノーツスピード(初期値は8.0f)
    //ノーツスピードは、アプリを閉じるまで同じでよいため、初期化は行わない
    public float NotesSpeed = 8.0f;

    /// <summary>
    /// ゲーム起動時に発火
    /// このスクリプトがアタッチされたオブジェクトを保存する
    /// </summary>
    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// クリアシーンを読み込んだ時、プレイヤーが死んだときに発火
    /// RunManagerに登録している変数等を初期化する
    /// </summary>
    public void InitializeRun()
    {
        Debug.Log("いろんなデータが初期化されました");

        CurrentNodeId = 0;
        MapData.Clear();
        PlayerIconPosition = new Vector2(-300, 0);
        PlayerHp = 50;
        PlayerAttackReset = 0;
        PlayerGuardReset = 0;
        PlayerGold = 0;
        CostReset = 8;
        RelicListNum = 0;

        for (int i = 0; i < HaveRelicData.Count; i++)
        {
            HaveRelicData[i].RelicInt = 0;
            HaveRelicData[i].RelicName = "";
            HaveRelicData[i].RelicSprite = null;
            HaveRelicData[i].RelicEffect = "";
        }
    }
}
