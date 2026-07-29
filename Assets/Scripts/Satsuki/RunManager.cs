using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// シーン遷移されると困る変数等の格納場所
/// </summary>
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public int CurrentNodeId = 0;

    public List<MapSceneController.NodeData> MapData = new();

    public Vector2 PlayerIconPosition = new Vector2(-300, 0);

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
    /// 新しくゲームを再開した時に発火する
    /// RunManagerに登録している変数等を初期化する
    /// タイトルシーンを読み込んだ時に発火させたい(今後実装)
    /// </summary>
    public void InitializeRun()
    {
        Debug.Log("いろんなデータが初期化されました");

        CurrentNodeId = 0;
        MapData.Clear();
        PlayerIconPosition = new Vector2(-300, 0);
    }
}
