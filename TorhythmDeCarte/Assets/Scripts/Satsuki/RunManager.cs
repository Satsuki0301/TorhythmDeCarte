using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// シーン遷移されると困る変数等の格納場所
/// </summary>
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public int CurrentNodeId = 0;

    public List<MapController.NodeData> MapData = new();

    public Vector2 PlayerIconPosition = new Vector2(0, -160);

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
    /// </summary>
    public void InitializeRun()
    {
        CurrentNodeId = 0;
        MapData.Clear();
        PlayerIconPosition = new Vector2(0, -160);
    }
}
