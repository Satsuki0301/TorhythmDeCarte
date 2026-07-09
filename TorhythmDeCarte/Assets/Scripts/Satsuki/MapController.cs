using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MapSceneのノードを管理する
/// </summary>
public class MapController : MonoBehaviour
{
    //ノードの登録
    [SerializeField] private Node nodePrefab;

    //親オブジェクトの登録
    [SerializeField] private Transform mapParent;

    //プレイヤーの現在位置
    private int currentNodeId = 0;

    private void Start()
    {
        //定義したマップのノードを生成する
        foreach (NodeData data in map)
        {
            //ノードの生成
            Node nodeObject = Instantiate(nodePrefab, mapParent);

            //生成したノードの場所変更
            nodeObject.GetComponent<RectTransform>().anchoredPosition = data.nodePosition;

            //Initializeを発火させ、データの登録
            nodeObject.Initialize(data);
        }
    }

    /// <summary>
    /// マップに存在するエリアの分類
    /// </summary>
    public enum NodeType
    {
        Takahito,
        Shop
    }

    /// <summary>
    /// マップのノードがそれぞれ持つデータ
    /// </summary>
    public class NodeData
    {
        public int id;
        public NodeType nodeType;
        public Vector2 nodePosition;
        public int nextNodeId;
    }

    //マップは一旦固定で行うため、3つ分のデータを作成
    private List<NodeData> map = new()
    {
        new NodeData()
        {
            id = 0,
            nodeType = NodeType.Takahito,
            nodePosition = new Vector2(0,-120),
            nextNodeId = 1
        },

        new NodeData()
        {
            id = 1,
            nodeType = NodeType.Shop,
            nodePosition = new Vector2(0,0),
            nextNodeId = 2
        },

        new NodeData()
        {
            id = 2,
            nodeType = NodeType.Takahito,
            nodePosition = new Vector2(0,120),
            nextNodeId = -1
        }
    };

    public void OnNodeClicked(Node node)
    {
        
    }
}
